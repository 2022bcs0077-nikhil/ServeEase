using Microsoft.EntityFrameworkCore;
using back.Data;
using back.DTOs.Common;
using back.DTOs.Worker;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class WorkerService : IWorkerService
    {
        private readonly ServEaseDbContext _context;

        public WorkerService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<WorkerProfileDto>> GetByIdAsync(int id)
        {
            var worker = await _context.WorkerProfiles
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (worker == null)
            {
                return ApiResponse<WorkerProfileDto>.ErrorResponse("Worker profile not found");
            }

            return ApiResponse<WorkerProfileDto>.SuccessResponse(MapToDto(worker));
        }

        public async Task<ApiResponse<WorkerProfileDto>> GetByUserIdAsync(int userId)
        {
            var worker = await _context.WorkerProfiles
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (worker == null)
            {
                return ApiResponse<WorkerProfileDto>.ErrorResponse("Worker profile not found");
            }

            return ApiResponse<WorkerProfileDto>.SuccessResponse(MapToDto(worker));
        }

        public async Task<ApiResponse<WorkerProfileDto>> CreateProfileAsync(int userId, CreateWorkerProfileDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<WorkerProfileDto>.ErrorResponse("User not found");
            }

            if (user.Role != UserRole.Worker)
            {
                return ApiResponse<WorkerProfileDto>.ErrorResponse("User is not registered as a worker");
            }

            var existingProfile = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == userId);
            if (existingProfile != null)
            {
                return ApiResponse<WorkerProfileDto>.ErrorResponse("Worker profile already exists");
            }

            var worker = new WorkerProfile
            {
                UserId = userId,
                Bio = dto.Bio,
                ServiceCategories = string.Join(",", dto.ServiceCategories.Select(c => (int)c)),
                ExperienceYears = dto.ExperienceYears,
                HourlyRate = dto.HourlyRate,
                ServiceRadius = dto.ServiceRadius,
                Status = WorkerStatus.Available,
                CreatedAt = DateTime.UtcNow
            };

            _context.WorkerProfiles.Add(worker);
            await _context.SaveChangesAsync();

            return ApiResponse<WorkerProfileDto>.SuccessResponse(
                await GetByIdAsync(worker.Id).ContinueWith(t => t.Result.Data!),
                "Worker profile created successfully"
            );
        }

        public async Task<ApiResponse<WorkerProfileDto>> UpdateProfileAsync(int userId, UpdateWorkerProfileDto dto)
        {
            var worker = await _context.WorkerProfiles
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (worker == null)
            {
                return ApiResponse<WorkerProfileDto>.ErrorResponse("Worker profile not found");
            }

            if (dto.Bio != null) worker.Bio = dto.Bio;
            if (dto.ServiceCategories != null)
            {
                worker.ServiceCategories = string.Join(",", dto.ServiceCategories.Select(c => (int)c));
            }
            if (dto.ExperienceYears.HasValue) worker.ExperienceYears = dto.ExperienceYears.Value;
            if (dto.HourlyRate.HasValue) worker.HourlyRate = dto.HourlyRate.Value;
            if (dto.ServiceRadius.HasValue) worker.ServiceRadius = dto.ServiceRadius.Value;

            worker.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<WorkerProfileDto>.SuccessResponse(MapToDto(worker), "Profile updated successfully");
        }

        public async Task<ApiResponse<PagedResponse<WorkerListDto>>> SearchAsync(WorkerSearchDto searchDto)
        {
            var query = _context.WorkerProfiles
                .Include(w => w.User)
                .Where(w => w.User.IsActive && w.Status == WorkerStatus.Available)
                .AsQueryable();

            if (searchDto.Category.HasValue)
            {
                var categoryValue = ((int)searchDto.Category.Value).ToString();
                query = query.Where(w => w.ServiceCategories.Contains(categoryValue));
            }

            if (searchDto.MinRating.HasValue)
            {
                query = query.Where(w => w.AverageRating >= searchDto.MinRating.Value);
            }

            if (searchDto.IsVerified.HasValue)
            {
                query = query.Where(w => w.IsVerified == searchDto.IsVerified.Value);
            }

            var totalCount = await query.CountAsync();

            var workers = await query
                .OrderByDescending(w => w.AverageRating)
                .ThenByDescending(w => w.CompletedTasks)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var workerDtos = workers.Select(w =>
            {
                var dto = new WorkerListDto
                {
                    Id = w.Id,
                    UserId = w.UserId,
                    FullName = w.User.FullName,
                    ProfileImageUrl = w.User.ProfileImageUrl,
                    ServiceCategories = ParseServiceCategories(w.ServiceCategories),
                    AverageRating = w.AverageRating,
                    TotalReviews = w.TotalReviews,
                    CompletedTasks = w.CompletedTasks,
                    HourlyRate = w.HourlyRate,
                    IsVerified = w.IsVerified,
                    Status = w.Status,
                    City = w.User.City
                };

                if (searchDto.Latitude.HasValue && searchDto.Longitude.HasValue &&
                    w.User.Latitude.HasValue && w.User.Longitude.HasValue)
                {
                    dto.Distance = CalculateDistance(
                        searchDto.Latitude.Value, searchDto.Longitude.Value,
                        w.User.Latitude.Value, w.User.Longitude.Value
                    );
                }

                return dto;
            }).ToList();

            // Filter by radius if provided
            if (searchDto.RadiusKm.HasValue && searchDto.Latitude.HasValue && searchDto.Longitude.HasValue)
            {
                workerDtos = workerDtos.Where(w => w.Distance <= searchDto.RadiusKm.Value).ToList();
            }

            return ApiResponse<PagedResponse<WorkerListDto>>.SuccessResponse(new PagedResponse<WorkerListDto>
            {
                Items = workerDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<WorkerListDto>>> GetNearbyWorkersAsync(
            double latitude, double longitude, double radiusKm, int page, int pageSize)
        {
            var searchDto = new WorkerSearchDto
            {
                Latitude = latitude,
                Longitude = longitude,
                RadiusKm = radiusKm,
                Page = page,
                PageSize = pageSize
            };

            return await SearchAsync(searchDto);
        }

        public async Task<ApiResponse<bool>> SetAvailabilityAsync(int userId, bool isAvailable)
        {
            var worker = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == userId);
            if (worker == null)
            {
                return ApiResponse<bool>.ErrorResponse("Worker profile not found");
            }

            // Cannot set to available if worker is locked to a task
            if (isAvailable && worker.CurrentTaskId.HasValue)
            {
                return ApiResponse<bool>.ErrorResponse("Cannot set to available while assigned to an active task");
            }

            worker.Status = isAvailable ? WorkerStatus.Available : WorkerStatus.Inactive;
            worker.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, 
                isAvailable ? "You are now available for tasks" : "You are now unavailable");
        }

        private static WorkerProfileDto MapToDto(WorkerProfile worker)
        {
            return new WorkerProfileDto
            {
                Id = worker.Id,
                UserId = worker.UserId,
                FullName = worker.User.FullName,
                Email = worker.User.Email,
                Phone = worker.User.Phone,
                Bio = worker.Bio,
                Status = worker.Status,
                ServiceCategories = ParseServiceCategories(worker.ServiceCategories),
                ExperienceYears = worker.ExperienceYears,
                HourlyRate = worker.HourlyRate,
                AverageRating = worker.AverageRating,
                TotalReviews = worker.TotalReviews,
                CompletedTasks = worker.CompletedTasks,
                ServiceRadius = worker.ServiceRadius,
                IsVerified = worker.IsVerified,
                ProfileImageUrl = worker.User.ProfileImageUrl,
                City = worker.User.City,
                CurrentTaskId = worker.CurrentTaskId
            };
        }

        private static List<ServiceCategory> ParseServiceCategories(string categories)
        {
            if (string.IsNullOrEmpty(categories))
                return new List<ServiceCategory>();

            return categories.Split(',')
                .Where(c => int.TryParse(c, out _))
                .Select(c => (ServiceCategory)int.Parse(c))
                .ToList();
        }

        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth's radius in kilometers
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180;
    }
}
