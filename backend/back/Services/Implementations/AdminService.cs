using Microsoft.EntityFrameworkCore;
using back.Data;
using back.DTOs.Admin;
using back.DTOs.Common;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly ServEaseDbContext _context;

        public AdminService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            var stats = new DashboardStatsDto
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalCustomers = await _context.Users.CountAsync(u => u.Role == UserRole.Customer),
                TotalWorkers = await _context.Users.CountAsync(u => u.Role == UserRole.Worker),
                ActiveWorkers = await _context.WorkerProfiles.CountAsync(w => w.Status == WorkerStatus.Available),
                TotalTasks = await _context.ServiceTasks.CountAsync(),
                OpenTasks = await _context.ServiceTasks.CountAsync(t => t.Status == ServiceTaskStatus.Open || t.Status == ServiceTaskStatus.Bidded),
                CompletedTasks = await _context.ServiceTasks.CountAsync(t => t.Status == ServiceTaskStatus.Completed),
                PendingComplaints = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Open || c.Status == ComplaintStatus.UnderReview),
                TotalRevenue = await _context.Payments.Where(p => p.Status == PaymentStatus.Completed).SumAsync(p => p.PlatformFee),
                MonthlyRevenue = await _context.Payments
                    .Where(p => p.Status == PaymentStatus.Completed && p.CompletedAt >= monthStart)
                    .SumAsync(p => p.PlatformFee)
            };

            return ApiResponse<DashboardStatsDto>.SuccessResponse(stats);
        }

        public async Task<ApiResponse<PagedResponse<UserManagementDto>>> GetUsersAsync(int page, int pageSize, string? search, string? role)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => 
                    u.FirstName.Contains(search) || 
                    u.LastName.Contains(search) || 
                    u.Email.Contains(search) ||
                    u.Phone.Contains(search));
            }

            if (!string.IsNullOrEmpty(role) && Enum.TryParse<UserRole>(role, true, out var userRole))
            {
                query = query.Where(u => u.Role == userRole);
            }

            var totalCount = await query.CountAsync();
            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserManagementDto
                {
                    Id = u.Id,
                    FullName = u.FirstName + " " + u.LastName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    IsEmailVerified = u.IsEmailVerified,
                    CreatedAt = u.CreatedAt,
                    TaskCount = u.Role == UserRole.Customer 
                        ? u.PostedTasks.Count 
                        : u.Role == UserRole.Worker 
                            ? _context.ServiceTasks.Count(t => t.AssignedWorker != null && t.AssignedWorker.UserId == u.Id)
                            : 0,
                    ComplaintCount = _context.Complaints.Count(c => c.AgainstId == u.Id)
                })
                .ToListAsync();

            return ApiResponse<PagedResponse<UserManagementDto>>.SuccessResponse(new PagedResponse<UserManagementDto>
            {
                Items = users,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<bool>> SuspendUserAsync(int adminId, SuspendUserDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResponse("User not found");
            }

            if (user.Role == UserRole.Admin)
            {
                return ApiResponse<bool>.ErrorResponse("Cannot suspend admin users");
            }

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;

            // If user is a worker, update worker status
            if (user.Role == UserRole.Worker)
            {
                var workerProfile = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == user.Id);
                if (workerProfile != null)
                {
                    workerProfile.Status = WorkerStatus.Suspended;
                    workerProfile.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, $"User suspended. Reason: {dto.Reason}");
        }

        public async Task<ApiResponse<bool>> ActivateUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResponse("User not found");
            }

            user.IsActive = true;
            user.UpdatedAt = DateTime.UtcNow;

            // If user is a worker, update worker status
            if (user.Role == UserRole.Worker)
            {
                var workerProfile = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == user.Id);
                if (workerProfile != null)
                {
                    workerProfile.Status = WorkerStatus.Available;
                    workerProfile.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "User activated successfully");
        }

        public async Task<ApiResponse<bool>> VerifyWorkerAsync(int workerId)
        {
            var worker = await _context.WorkerProfiles.FindAsync(workerId);
            if (worker == null)
            {
                return ApiResponse<bool>.ErrorResponse("Worker profile not found");
            }

            worker.IsVerified = true;
            worker.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "Worker verified successfully");
        }

        public async Task<ApiResponse<List<ServiceCategoryDto>>> GetServiceCategoriesAsync()
        {
            var categories = await _context.ServiceCategories
                .OrderBy(c => c.Name)
                .Select(c => new ServiceCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IconUrl = c.IconUrl,
                    IsActive = c.IsActive
                })
                .ToListAsync();

            return ApiResponse<List<ServiceCategoryDto>>.SuccessResponse(categories);
        }

        public async Task<ApiResponse<ServiceCategoryDto>> CreateServiceCategoryAsync(CreateServiceCategoryDto dto)
        {
            var category = new ServiceCategoryEntity
            {
                Name = dto.Name,
                Description = dto.Description,
                IconUrl = dto.IconUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ServiceCategories.Add(category);
            await _context.SaveChangesAsync();

            return ApiResponse<ServiceCategoryDto>.SuccessResponse(new ServiceCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IconUrl = category.IconUrl,
                IsActive = category.IsActive
            }, "Service category created successfully");
        }

        public async Task<ApiResponse<ServiceCategoryDto>> UpdateServiceCategoryAsync(int id, CreateServiceCategoryDto dto)
        {
            var category = await _context.ServiceCategories.FindAsync(id);
            if (category == null)
            {
                return ApiResponse<ServiceCategoryDto>.ErrorResponse("Service category not found");
            }

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.IconUrl = dto.IconUrl;

            await _context.SaveChangesAsync();

            return ApiResponse<ServiceCategoryDto>.SuccessResponse(new ServiceCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IconUrl = category.IconUrl,
                IsActive = category.IsActive
            }, "Service category updated successfully");
        }

        public async Task<ApiResponse<bool>> ToggleServiceCategoryAsync(int id)
        {
            var category = await _context.ServiceCategories.FindAsync(id);
            if (category == null)
            {
                return ApiResponse<bool>.ErrorResponse("Service category not found");
            }

            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, 
                category.IsActive ? "Service category activated" : "Service category deactivated");
        }

        public async Task<ApiResponse<ReportDto>> GetReportAsync(DateTime startDate, DateTime endDate)
        {
            var tasks = await _context.ServiceTasks
                .Where(t => t.CreatedAt >= startDate && t.CreatedAt <= endDate)
                .ToListAsync();

            var payments = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Completed && p.CompletedAt >= startDate && p.CompletedAt <= endDate)
                .ToListAsync();

            var users = await _context.Users
                .Where(u => u.CreatedAt >= startDate && u.CreatedAt <= endDate)
                .ToListAsync();

            var categoryBreakdown = tasks
                .GroupBy(t => t.Category)
                .Select(g => new CategoryReportDto
                {
                    Category = g.Key,
                    CategoryName = g.Key.ToString(),
                    TaskCount = g.Count(),
                    Revenue = payments.Where(p => tasks.Any(t => t.Id == p.TaskId && t.Category == g.Key)).Sum(p => p.PlatformFee)
                })
                .ToList();

            var report = new ReportDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TasksCreated = tasks.Count,
                TasksCompleted = tasks.Count(t => t.Status == ServiceTaskStatus.Completed),
                Revenue = payments.Sum(p => p.PlatformFee),
                NewUsers = users.Count(u => u.Role == UserRole.Customer),
                NewWorkers = users.Count(u => u.Role == UserRole.Worker),
                CategoryBreakdown = categoryBreakdown
            };

            return ApiResponse<ReportDto>.SuccessResponse(report);
        }
    }
}
