using Microsoft.EntityFrameworkCore;
using back.Data;
using back.DTOs.Bid;
using back.DTOs.Common;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class BidService : IBidService
    {
        private readonly ServEaseDbContext _context;

        public BidService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<BidDto>> GetByIdAsync(int id)
        {
            var bid = await _context.Bids
                .Include(b => b.Task)
                .Include(b => b.Worker)
                    .ThenInclude(w => w.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bid == null)
            {
                return ApiResponse<BidDto>.ErrorResponse("Bid not found");
            }

            return ApiResponse<BidDto>.SuccessResponse(MapToDto(bid));
        }

        public async Task<ApiResponse<BidDto>> CreateAsync(int workerUserId, CreateBidDto dto)
        {
            // Get worker profile
            var worker = await _context.WorkerProfiles
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.UserId == workerUserId);

            if (worker == null)
            {
                return ApiResponse<BidDto>.ErrorResponse("Worker profile not found");
            }

            // WORKER LOCKING RULE: Check if worker is already assigned to a task
            // Note: Allow workers with multiple bids, only restrict if already fully assigned and active
            if (worker.Status == WorkerStatus.Suspended)
            {
                return ApiResponse<BidDto>.ErrorResponse("Your account is suspended. You cannot place bids.");
            }

            // Allow workers to place bids even if they're working on another task
            // The system will prevent assignment if already busy, but bidding is allowed

            // Get task
            var task = await _context.ServiceTasks.FindAsync(dto.TaskId);
            if (task == null)
            {
                return ApiResponse<BidDto>.ErrorResponse("Task not found");
            }

            // Check if task is open for bidding
            if (task.Status != ServiceTaskStatus.Open && task.Status != ServiceTaskStatus.Bidded)
            {
                return ApiResponse<BidDto>.ErrorResponse("This task is not open for bidding");
            }

            // Check if worker already bid on this task
            var existingBid = await _context.Bids
                .FirstOrDefaultAsync(b => b.TaskId == dto.TaskId && b.WorkerId == worker.Id);

            if (existingBid != null)
            {
                return ApiResponse<BidDto>.ErrorResponse("You have already placed a bid on this task");
            }

            // Check if worker's service category matches task category
            // Only validate if worker has service categories defined
            if (!string.IsNullOrWhiteSpace(worker.ServiceCategories))
            {
                var workerCategories = worker.ServiceCategories.Split(',')
                    .Where(c => !string.IsNullOrWhiteSpace(c) && int.TryParse(c.Trim(), out _))
                    .Select(c => (ServiceCategory)int.Parse(c.Trim()))
                    .ToList();

                if (workerCategories.Any() && !workerCategories.Contains(task.Category))
                {
                    return ApiResponse<BidDto>.ErrorResponse("This task category is not in your service list");
                }
            }
            // If worker hasn't specified service categories yet, allow bidding

            var bid = new Bid
            {
                TaskId = dto.TaskId,
                WorkerId = worker.Id,
                WorkerUserId = workerUserId,
                Amount = dto.Amount,
                Proposal = dto.Proposal,
                EstimatedHours = dto.EstimatedHours,
                Status = BidStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bids.Add(bid);

            // Update task status to Bidded if it was Open
            if (task.Status == ServiceTaskStatus.Open)
            {
                task.Status = ServiceTaskStatus.Bidded;
                task.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(bid.Id);
        }

        public async Task<ApiResponse<BidDto>> UpdateAsync(int bidId, int workerUserId, UpdateBidDto dto)
        {
            var bid = await _context.Bids
                .Include(b => b.Task)
                .FirstOrDefaultAsync(b => b.Id == bidId);

            if (bid == null)
            {
                return ApiResponse<BidDto>.ErrorResponse("Bid not found");
            }

            if (bid.WorkerUserId != workerUserId)
            {
                return ApiResponse<BidDto>.ErrorResponse("Not authorized to update this bid");
            }

            if (bid.Status != BidStatus.Pending)
            {
                return ApiResponse<BidDto>.ErrorResponse("Can only update pending bids");
            }

            if (dto.Amount.HasValue) bid.Amount = dto.Amount.Value;
            if (dto.Proposal != null) bid.Proposal = dto.Proposal;
            if (dto.EstimatedHours.HasValue) bid.EstimatedHours = dto.EstimatedHours.Value;

            bid.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetByIdAsync(bid.Id);
        }

        public async Task<ApiResponse<bool>> WithdrawAsync(int bidId, int workerUserId)
        {
            var bid = await _context.Bids.FindAsync(bidId);
            if (bid == null)
            {
                return ApiResponse<bool>.ErrorResponse("Bid not found");
            }

            if (bid.WorkerUserId != workerUserId)
            {
                return ApiResponse<bool>.ErrorResponse("Not authorized to withdraw this bid");
            }

            if (bid.Status != BidStatus.Pending)
            {
                return ApiResponse<bool>.ErrorResponse("Can only withdraw pending bids");
            }

            bid.Status = BidStatus.Withdrawn;
            bid.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Bid withdrawn successfully");
        }

        public async Task<ApiResponse<PagedResponse<BidDto>>> GetTaskBidsAsync(int taskId, int page, int pageSize)
        {
            var query = _context.Bids
                .Include(b => b.Worker)
                    .ThenInclude(w => w.User)
                .Include(b => b.Task)
                .Where(b => b.TaskId == taskId && b.Status == BidStatus.Pending)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var bids = await query
                .OrderBy(b => b.Amount)
                .ThenByDescending(b => b.Worker.AverageRating)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<BidDto>>.SuccessResponse(new PagedResponse<BidDto>
            {
                Items = bids.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<BidListDto>>> GetWorkerBidsAsync(int workerUserId, int page, int pageSize)
        {
            var query = _context.Bids
                .Include(b => b.Task)
                .Include(b => b.Worker)
                    .ThenInclude(w => w.User)
                .Where(b => b.WorkerUserId == workerUserId)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var bids = await query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var bidDtos = bids.Select(b => new BidListDto
            {
                Id = b.Id,
                TaskId = b.TaskId,
                TaskTitle = b.Task.Title,
                WorkerName = b.Worker.User.FullName,
                WorkerRating = b.Worker.AverageRating,
                Amount = b.Amount,
                EstimatedHours = b.EstimatedHours,
                Status = b.Status,
                CreatedAt = b.CreatedAt
            }).ToList();

            return ApiResponse<PagedResponse<BidListDto>>.SuccessResponse(new PagedResponse<BidListDto>
            {
                Items = bidDtos,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<BidDto>> AcceptBidAsync(int bidId, int customerId)
        {
            var bid = await _context.Bids
                .Include(b => b.Task)
                .Include(b => b.Worker)
                    .ThenInclude(w => w.User)
                .FirstOrDefaultAsync(b => b.Id == bidId);

            if (bid == null)
            {
                return ApiResponse<BidDto>.ErrorResponse("Bid not found");
            }

            if (bid.Task.CustomerId != customerId)
            {
                return ApiResponse<BidDto>.ErrorResponse("Not authorized to accept this bid");
            }

            if (bid.Status != BidStatus.Pending)
            {
                return ApiResponse<BidDto>.ErrorResponse("This bid is no longer pending");
            }

            if (bid.Task.Status != ServiceTaskStatus.Open && bid.Task.Status != ServiceTaskStatus.Bidded)
            {
                return ApiResponse<BidDto>.ErrorResponse("This task is no longer open for assignment");
            }

            // WORKER LOCKING RULE: Double-check worker is still available
            if (bid.Worker.Status == WorkerStatus.Busy || bid.Worker.CurrentTaskId.HasValue)
            {
                // Reject this bid automatically
                bid.Status = BidStatus.Rejected;
                bid.RejectedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return ApiResponse<BidDto>.ErrorResponse(
                    "This worker is no longer available. They have been assigned to another task.");
            }

            // Accept the bid
            bid.Status = BidStatus.Accepted;
            bid.AcceptedAt = DateTime.UtcNow;
            bid.UpdatedAt = DateTime.UtcNow;

            // Assign worker to task and LOCK them
            bid.Task.AssignedWorkerId = bid.WorkerId;
            bid.Task.Status = ServiceTaskStatus.Assigned;
            bid.Task.FinalPrice = bid.Amount;
            bid.Task.AssignedAt = DateTime.UtcNow;
            bid.Task.UpdatedAt = DateTime.UtcNow;

            // WORKER LOCKING: Set worker as busy and assign current task
            bid.Worker.Status = WorkerStatus.Busy;
            bid.Worker.CurrentTaskId = bid.Task.Id;
            bid.Worker.UpdatedAt = DateTime.UtcNow;

            // Reject all other pending bids for this task
            var otherBids = await _context.Bids
                .Where(b => b.TaskId == bid.TaskId && b.Id != bidId && b.Status == BidStatus.Pending)
                .ToListAsync();

            foreach (var otherBid in otherBids)
            {
                otherBid.Status = BidStatus.Rejected;
                otherBid.RejectedAt = DateTime.UtcNow;
                otherBid.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(bid.Id);
        }

        public async Task<ApiResponse<bool>> RejectBidAsync(int bidId, int customerId)
        {
            var bid = await _context.Bids
                .Include(b => b.Task)
                .FirstOrDefaultAsync(b => b.Id == bidId);

            if (bid == null)
            {
                return ApiResponse<bool>.ErrorResponse("Bid not found");
            }

            if (bid.Task.CustomerId != customerId)
            {
                return ApiResponse<bool>.ErrorResponse("Not authorized to reject this bid");
            }

            if (bid.Status != BidStatus.Pending)
            {
                return ApiResponse<bool>.ErrorResponse("This bid is no longer pending");
            }

            bid.Status = BidStatus.Rejected;
            bid.RejectedAt = DateTime.UtcNow;
            bid.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "Bid rejected successfully");
        }

        private static BidDto MapToDto(Bid bid)
        {
            return new BidDto
            {
                Id = bid.Id,
                TaskId = bid.TaskId,
                TaskTitle = bid.Task?.Title ?? "",
                WorkerId = bid.WorkerId,
                WorkerUserId = bid.WorkerUserId,
                WorkerName = bid.Worker?.User?.FullName ?? "",
                WorkerProfileImage = bid.Worker?.User?.ProfileImageUrl,
                WorkerRating = bid.Worker?.AverageRating ?? 0,
                WorkerCompletedTasks = bid.Worker?.CompletedTasks ?? 0,
                WorkerIsVerified = bid.Worker?.IsVerified ?? false,
                Amount = bid.Amount,
                Proposal = bid.Proposal,
                EstimatedHours = bid.EstimatedHours,
                Status = bid.Status,
                StatusName = bid.Status.ToString(),
                CreatedAt = bid.CreatedAt
            };
        }
    }
}
