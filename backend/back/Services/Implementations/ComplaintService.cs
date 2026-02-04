using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using back.Data;
using back.DTOs.Common;
using back.DTOs.Complaint;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class ComplaintService : IComplaintService
    {
        private readonly ServEaseDbContext _context;

        public ComplaintService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<ComplaintDto>> GetByIdAsync(int id)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Task)
                .Include(c => c.FiledBy)
                .Include(c => c.Against)
                .Include(c => c.ResolvedBy)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (complaint == null)
            {
                return ApiResponse<ComplaintDto>.ErrorResponse("Complaint not found");
            }

            return ApiResponse<ComplaintDto>.SuccessResponse(MapToDto(complaint));
        }

        public async Task<ApiResponse<ComplaintDto>> CreateAsync(int filedById, CreateComplaintDto dto)
        {
            var task = await _context.ServiceTasks
                .Include(t => t.Customer)
                .Include(t => t.AssignedWorker)
                    .ThenInclude(w => w!.User)
                .FirstOrDefaultAsync(t => t.Id == dto.TaskId);

            if (task == null)
            {
                return ApiResponse<ComplaintDto>.ErrorResponse("Task not found");
            }

            var filedBy = await _context.Users.FindAsync(filedById);
            if (filedBy == null)
            {
                return ApiResponse<ComplaintDto>.ErrorResponse("User not found");
            }

            int againstId;

            // Determine who the complaint is against
            if (task.CustomerId == filedById)
            {
                // Customer filing against worker
                if (task.AssignedWorker == null)
                {
                    return ApiResponse<ComplaintDto>.ErrorResponse("No worker assigned to this task");
                }
                againstId = task.AssignedWorker.UserId;
            }
            else if (task.AssignedWorker?.UserId == filedById)
            {
                // Worker filing against customer
                againstId = task.CustomerId;
            }
            else
            {
                return ApiResponse<ComplaintDto>.ErrorResponse("Not authorized to file complaint for this task");
            }

            var complaint = new Complaint
            {
                TaskId = dto.TaskId,
                FiledById = filedById,
                AgainstId = againstId,
                Subject = dto.Subject,
                Description = dto.Description,
                Evidence = dto.Evidence != null ? JsonSerializer.Serialize(dto.Evidence) : null,
                Status = ComplaintStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(complaint.Id);
        }

        public async Task<ApiResponse<PagedResponse<ComplaintListDto>>> GetUserComplaintsAsync(int userId, int page, int pageSize)
        {
            var query = _context.Complaints
                .Include(c => c.Task)
                .Include(c => c.FiledBy)
                .Include(c => c.Against)
                .Where(c => c.FiledById == userId || c.AgainstId == userId)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var complaints = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<ComplaintListDto>>.SuccessResponse(new PagedResponse<ComplaintListDto>
            {
                Items = complaints.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<ComplaintListDto>>> GetAllComplaintsAsync(ComplaintStatus? status, int page, int pageSize)
        {
            var query = _context.Complaints
                .Include(c => c.Task)
                .Include(c => c.FiledBy)
                .Include(c => c.Against)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            var totalCount = await query.CountAsync();
            var complaints = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<ComplaintListDto>>.SuccessResponse(new PagedResponse<ComplaintListDto>
            {
                Items = complaints.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<ComplaintDto>> ResolveAsync(int adminId, ResolveComplaintDto dto)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Against)
                .FirstOrDefaultAsync(c => c.Id == dto.ComplaintId);

            if (complaint == null)
            {
                return ApiResponse<ComplaintDto>.ErrorResponse("Complaint not found");
            }

            if (complaint.Status == ComplaintStatus.Resolved || complaint.Status == ComplaintStatus.Dismissed)
            {
                return ApiResponse<ComplaintDto>.ErrorResponse("Complaint is already resolved");
            }

            complaint.Status = dto.Status;
            complaint.Resolution = dto.Resolution;
            complaint.ResolvedById = adminId;
            complaint.ResolvedAt = DateTime.UtcNow;
            complaint.UpdatedAt = DateTime.UtcNow;

            // Suspend user if requested
            if (dto.SuspendUser)
            {
                complaint.Against.IsActive = false;
                complaint.Against.UpdatedAt = DateTime.UtcNow;

                // If user is a worker, update worker status
                var workerProfile = await _context.WorkerProfiles
                    .FirstOrDefaultAsync(w => w.UserId == complaint.AgainstId);

                if (workerProfile != null)
                {
                    workerProfile.Status = WorkerStatus.Suspended;
                    workerProfile.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(complaint.Id);
        }

        private static ComplaintDto MapToDto(Complaint complaint)
        {
            return new ComplaintDto
            {
                Id = complaint.Id,
                TaskId = complaint.TaskId,
                TaskTitle = complaint.Task?.Title ?? "",
                FiledById = complaint.FiledById,
                FiledByName = complaint.FiledBy?.FullName ?? "",
                FiledByRole = complaint.FiledBy?.Role ?? UserRole.Customer,
                AgainstId = complaint.AgainstId,
                AgainstName = complaint.Against?.FullName ?? "",
                AgainstRole = complaint.Against?.Role ?? UserRole.Customer,
                Subject = complaint.Subject,
                Description = complaint.Description,
                Status = complaint.Status,
                StatusName = complaint.Status.ToString(),
                Evidence = !string.IsNullOrEmpty(complaint.Evidence) 
                    ? JsonSerializer.Deserialize<List<string>>(complaint.Evidence) 
                    : null,
                ResolvedById = complaint.ResolvedById,
                ResolvedByName = complaint.ResolvedBy?.FullName,
                Resolution = complaint.Resolution,
                CreatedAt = complaint.CreatedAt,
                ResolvedAt = complaint.ResolvedAt
            };
        }

        private static ComplaintListDto MapToListDto(Complaint complaint)
        {
            return new ComplaintListDto
            {
                Id = complaint.Id,
                TaskTitle = complaint.Task?.Title ?? "",
                FiledByName = complaint.FiledBy?.FullName ?? "",
                AgainstName = complaint.Against?.FullName ?? "",
                Subject = complaint.Subject,
                Status = complaint.Status,
                CreatedAt = complaint.CreatedAt
            };
        }
    }
}
