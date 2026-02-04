using Microsoft.EntityFrameworkCore;
using back.Data;
using back.DTOs.Common;
using back.DTOs.Review;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly ServEaseDbContext _context;

        public ReviewService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<ReviewDto>> GetByIdAsync(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.Task)
                .Include(r => r.Reviewer)
                .Include(r => r.Reviewee)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Review not found");
            }

            return ApiResponse<ReviewDto>.SuccessResponse(MapToDto(review));
        }

        public async Task<ApiResponse<ReviewDto>> CreateAsync(int reviewerId, CreateReviewDto dto)
        {
            var task = await _context.ServiceTasks
                .Include(t => t.Customer)
                .Include(t => t.AssignedWorker)
                    .ThenInclude(w => w!.User)
                .FirstOrDefaultAsync(t => t.Id == dto.TaskId);

            if (task == null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Task not found");
            }

            if (task.Status != ServiceTaskStatus.Completed)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Can only review completed tasks");
            }

            var reviewer = await _context.Users.FindAsync(reviewerId);
            if (reviewer == null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Reviewer not found");
            }

            int revieweeId;
            bool isWorkerReview;

            // Determine who is being reviewed
            if (task.CustomerId == reviewerId)
            {
                // Customer reviewing worker
                revieweeId = task.AssignedWorker!.UserId;
                isWorkerReview = true;
            }
            else if (task.AssignedWorker?.UserId == reviewerId)
            {
                // Worker reviewing customer
                revieweeId = task.CustomerId;
                isWorkerReview = false;
            }
            else
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Not authorized to review this task");
            }

            // Check if review already exists
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.TaskId == dto.TaskId && 
                                         r.ReviewerId == reviewerId && 
                                         r.RevieweeId == revieweeId);

            if (existingReview != null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("You have already reviewed this task");
            }

            var review = new Review
            {
                TaskId = dto.TaskId,
                ReviewerId = reviewerId,
                RevieweeId = revieweeId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                IsWorkerReview = isWorkerReview,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Update worker's average rating if this is a worker review
            if (isWorkerReview)
            {
                await UpdateWorkerRating(task.AssignedWorker!.Id);
            }

            return await GetByIdAsync(review.Id);
        }

        public async Task<ApiResponse<PagedResponse<ReviewListDto>>> GetWorkerReviewsAsync(int workerUserId, int page, int pageSize)
        {
            var query = _context.Reviews
                .Include(r => r.Reviewer)
                .Where(r => r.RevieweeId == workerUserId && r.IsWorkerReview && r.IsVisible)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<ReviewListDto>>.SuccessResponse(new PagedResponse<ReviewListDto>
            {
                Items = reviews.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<ReviewListDto>>> GetTaskReviewsAsync(int taskId, int page, int pageSize)
        {
            var query = _context.Reviews
                .Include(r => r.Reviewer)
                .Where(r => r.TaskId == taskId && r.IsVisible)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<ReviewListDto>>.SuccessResponse(new PagedResponse<ReviewListDto>
            {
                Items = reviews.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<ReviewSummaryDto>> GetWorkerReviewSummaryAsync(int workerUserId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.RevieweeId == workerUserId && r.IsWorkerReview && r.IsVisible)
                .ToListAsync();

            var summary = new ReviewSummaryDto
            {
                AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                TotalReviews = reviews.Count,
                FiveStarCount = reviews.Count(r => r.Rating == 5),
                FourStarCount = reviews.Count(r => r.Rating == 4),
                ThreeStarCount = reviews.Count(r => r.Rating == 3),
                TwoStarCount = reviews.Count(r => r.Rating == 2),
                OneStarCount = reviews.Count(r => r.Rating == 1)
            };

            return ApiResponse<ReviewSummaryDto>.SuccessResponse(summary);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int reviewId, int adminId)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null)
            {
                return ApiResponse<bool>.ErrorResponse("Review not found");
            }

            review.IsVisible = false;
            review.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Recalculate worker rating if needed
            if (review.IsWorkerReview)
            {
                var worker = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == review.RevieweeId);
                if (worker != null)
                {
                    await UpdateWorkerRating(worker.Id);
                }
            }

            return ApiResponse<bool>.SuccessResponse(true, "Review hidden successfully");
        }

        private async Task UpdateWorkerRating(int workerProfileId)
        {
            var worker = await _context.WorkerProfiles.FindAsync(workerProfileId);
            if (worker == null) return;

            var reviews = await _context.Reviews
                .Where(r => r.RevieweeId == worker.UserId && r.IsWorkerReview && r.IsVisible)
                .ToListAsync();

            worker.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            worker.TotalReviews = reviews.Count;
            worker.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        private static ReviewDto MapToDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                TaskId = review.TaskId,
                TaskTitle = review.Task?.Title ?? "",
                ReviewerId = review.ReviewerId,
                ReviewerName = review.Reviewer?.FullName ?? "",
                ReviewerProfileImage = review.Reviewer?.ProfileImageUrl,
                RevieweeId = review.RevieweeId,
                RevieweeName = review.Reviewee?.FullName ?? "",
                Rating = review.Rating,
                Comment = review.Comment,
                IsWorkerReview = review.IsWorkerReview,
                CreatedAt = review.CreatedAt
            };
        }

        private static ReviewListDto MapToListDto(Review review)
        {
            return new ReviewListDto
            {
                Id = review.Id,
                ReviewerName = review.Reviewer?.FullName ?? "",
                ReviewerProfileImage = review.Reviewer?.ProfileImageUrl,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
