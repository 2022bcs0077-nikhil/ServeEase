using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using back.Data;
using back.DTOs.Common;
using back.DTOs.Task;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly ServEaseDbContext _context;

        public TaskService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<ServiceTaskDto>> GetByIdAsync(int id)
        {
            var task = await _context.ServiceTasks
                .Include(t => t.Customer)
                .Include(t => t.AssignedWorker)
                    .ThenInclude(w => w!.User)
                .Include(t => t.Bids)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Task not found");
            }

            return ApiResponse<ServiceTaskDto>.SuccessResponse(MapToDto(task));
        }

        public async Task<ApiResponse<ServiceTaskDto>> CreateAsync(int customerId, CreateTaskDto dto)
        {
            var customer = await _context.Users.FindAsync(customerId);
            if (customer == null || customer.Role != UserRole.Customer)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Invalid customer");
            }

            var task = new ServiceTask
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                Status = ServiceTaskStatus.Open,
                CustomerId = customerId,
                Address = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                EstimatedBudget = dto.EstimatedBudget,
                PreferredDate = dto.PreferredDate,
                PreferredTimeSlot = dto.PreferredTimeSlot,
                Images = dto.Images != null ? JsonSerializer.Serialize(dto.Images) : null,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.ServiceTasks.Add(task);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(task.Id);
        }

        public async Task<ApiResponse<ServiceTaskDto>> UpdateAsync(int taskId, int userId, UpdateTaskDto dto)
        {
            var task = await _context.ServiceTasks.FindAsync(taskId);
            if (task == null)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Task not found");
            }

            if (task.CustomerId != userId)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Not authorized to update this task");
            }

            if (task.Status != ServiceTaskStatus.Open)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Can only update open tasks");
            }

            if (dto.Title != null) task.Title = dto.Title;
            if (dto.Description != null) task.Description = dto.Description;
            if (dto.Address != null) task.Address = dto.Address;
            if (dto.City != null) task.City = dto.City;
            if (dto.ZipCode != null) task.ZipCode = dto.ZipCode;
            if (dto.Latitude.HasValue) task.Latitude = dto.Latitude.Value;
            if (dto.Longitude.HasValue) task.Longitude = dto.Longitude.Value;
            if (dto.EstimatedBudget.HasValue) task.EstimatedBudget = dto.EstimatedBudget;
            if (dto.PreferredDate.HasValue) task.PreferredDate = dto.PreferredDate;
            if (dto.PreferredTimeSlot != null) task.PreferredTimeSlot = dto.PreferredTimeSlot;
            if (dto.Images != null) task.Images = JsonSerializer.Serialize(dto.Images);
            if (dto.Notes != null) task.Notes = dto.Notes;

            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetByIdAsync(task.Id);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int taskId, int userId)
        {
            var task = await _context.ServiceTasks.FindAsync(taskId);
            if (task == null)
            {
                return ApiResponse<bool>.ErrorResponse("Task not found");
            }

            if (task.CustomerId != userId)
            {
                return ApiResponse<bool>.ErrorResponse("Not authorized to delete this task");
            }

            if (task.Status != ServiceTaskStatus.Open)
            {
                return ApiResponse<bool>.ErrorResponse("Can only delete open tasks");
            }

            _context.ServiceTasks.Remove(task);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Task deleted successfully");
        }

        public async Task<ApiResponse<PagedResponse<TaskListDto>>> GetCustomerTasksAsync(
            int customerId, ServiceTaskStatus? status, int page, int pageSize)
        {
            var query = _context.ServiceTasks
                .Include(t => t.Bids)
                .Where(t => t.CustomerId == customerId)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            var totalCount = await query.CountAsync();
            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<TaskListDto>>.SuccessResponse(new PagedResponse<TaskListDto>
            {
                Items = tasks.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<TaskListDto>>> GetWorkerTasksAsync(
            int workerId, ServiceTaskStatus? status, int page, int pageSize)
        {
            var worker = await _context.WorkerProfiles
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.UserId == workerId);
            if (worker == null)
            {
                return ApiResponse<PagedResponse<TaskListDto>>.ErrorResponse("Worker profile not found");
            }

            // Get open tasks matching the worker's zipcode (from their user profile)
            var query = _context.ServiceTasks
                .Include(t => t.Bids)
                .Where(t => t.Status == ServiceTaskStatus.Open && t.ZipCode == worker.User.ZipCode)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            var totalCount = await query.CountAsync();
            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<TaskListDto>>.SuccessResponse(new PagedResponse<TaskListDto>
            {
                Items = tasks.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<TaskListDto>>> GetAssignedTasksAsync(
            int workerId, ServiceTaskStatus? status, int page, int pageSize)
        {
            var worker = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == workerId);
            if (worker == null)
            {
                return ApiResponse<PagedResponse<TaskListDto>>.ErrorResponse("Worker profile not found");
            }

            var query = _context.ServiceTasks
                .Include(t => t.Bids)
                .Where(t => t.AssignedWorkerId == worker.Id)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            var totalCount = await query.CountAsync();
            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<TaskListDto>>.SuccessResponse(new PagedResponse<TaskListDto>
            {
                Items = tasks.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<TaskListDto>>> SearchTasksAsync(TaskSearchDto searchDto)
        {
            var query = _context.ServiceTasks
                .Include(t => t.Bids)
                .Where(t => t.Status == ServiceTaskStatus.Open)
                .AsQueryable();

            if (searchDto.Category.HasValue)
            {
                query = query.Where(t => t.Category == searchDto.Category.Value);
            }

            if (searchDto.Status.HasValue)
            {
                query = query.Where(t => t.Status == searchDto.Status.Value);
            }

            if (!string.IsNullOrEmpty(searchDto.City))
            {
                query = query.Where(t => t.City.Contains(searchDto.City));
            }

            if (searchDto.MinBudget.HasValue)
            {
                query = query.Where(t => t.EstimatedBudget >= searchDto.MinBudget.Value);
            }

            if (searchDto.MaxBudget.HasValue)
            {
                query = query.Where(t => t.EstimatedBudget <= searchDto.MaxBudget.Value);
            }

            if (searchDto.FromDate.HasValue)
            {
                query = query.Where(t => t.PreferredDate >= searchDto.FromDate.Value);
            }

            if (searchDto.ToDate.HasValue)
            {
                query = query.Where(t => t.PreferredDate <= searchDto.ToDate.Value);
            }

            var totalCount = await query.CountAsync();
            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var taskDtos = tasks.Select(t =>
            {
                var dto = MapToListDto(t);
                if (searchDto.Latitude.HasValue && searchDto.Longitude.HasValue)
                {
                    dto.Distance = CalculateDistance(
                        searchDto.Latitude.Value, searchDto.Longitude.Value,
                        t.Latitude, t.Longitude
                    );
                }
                return dto;
            }).ToList();

            // Filter by radius
            if (searchDto.RadiusKm.HasValue && searchDto.Latitude.HasValue && searchDto.Longitude.HasValue)
            {
                taskDtos = taskDtos.Where(t => t.Distance <= searchDto.RadiusKm.Value).ToList();
            }

            return ApiResponse<PagedResponse<TaskListDto>>.SuccessResponse(new PagedResponse<TaskListDto>
            {
                Items = taskDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<TaskListDto>>> GetNearbyOpenTasksAsync(
            int workerId, double latitude, double longitude, double radiusKm, int page, int pageSize)
        {
            var worker = await _context.WorkerProfiles.FirstOrDefaultAsync(w => w.UserId == workerId);
            if (worker == null)
            {
                return ApiResponse<PagedResponse<TaskListDto>>.ErrorResponse("Worker profile not found");
            }

            // Worker must be available to view tasks
            if (worker.Status != WorkerStatus.Available)
            {
                return ApiResponse<PagedResponse<TaskListDto>>.ErrorResponse(
                    "You must be available to view open tasks. Complete your current task first.");
            }

            var workerCategories = worker.ServiceCategories.Split(',')
                .Where(c => int.TryParse(c, out _))
                .Select(c => (ServiceCategory)int.Parse(c))
                .ToList();

            var searchDto = new TaskSearchDto
            {
                Latitude = latitude,
                Longitude = longitude,
                RadiusKm = radiusKm,
                Page = page,
                PageSize = pageSize
            };

            var result = await SearchTasksAsync(searchDto);
            
            // Filter by worker's service categories
            if (result.Success && result.Data != null)
            {
                result.Data.Items = result.Data.Items
                    .Where(t => workerCategories.Contains(t.Category))
                    .ToList();
            }

            return result;
        }

        public async Task<ApiResponse<ServiceTaskDto>> UpdateStatusAsync(int taskId, int userId, UpdateTaskStatusDto dto)
        {
            var task = await _context.ServiceTasks
                .Include(t => t.AssignedWorker)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Task not found");
            }

            // Validate status transition and authorization
            var validationResult = ValidateStatusTransition(task, dto.Status, userId);
            if (!validationResult.Success)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse(validationResult.Message);
            }

            var oldStatus = task.Status;
            task.Status = dto.Status;
            task.Notes = dto.Notes ?? task.Notes;
            task.UpdatedAt = DateTime.UtcNow;

            // Handle status-specific logic
            switch (dto.Status)
            {
                case ServiceTaskStatus.InProgress:
                    task.StartedAt = DateTime.UtcNow;
                    break;

                case ServiceTaskStatus.Completed:
                    task.CompletedAt = DateTime.UtcNow;
                    // Release the worker
                    if (task.AssignedWorker != null)
                    {
                        task.AssignedWorker.CurrentTaskId = null;
                        task.AssignedWorker.Status = WorkerStatus.Available;
                        task.AssignedWorker.CompletedTasks++;
                        task.AssignedWorker.UpdatedAt = DateTime.UtcNow;
                    }
                    break;

                case ServiceTaskStatus.Cancelled:
                    // Release the worker if assigned
                    if (task.AssignedWorker != null)
                    {
                        task.AssignedWorker.CurrentTaskId = null;
                        task.AssignedWorker.Status = WorkerStatus.Available;
                        task.AssignedWorker.UpdatedAt = DateTime.UtcNow;
                    }
                    break;
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(task.Id);
        }

        public async Task<ApiResponse<ServiceTaskDto>> ExtendTaskAsync(int taskId, int customerId, ExtendTaskDto dto)
        {
            var parentTask = await _context.ServiceTasks
                .Include(t => t.AssignedWorker)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (parentTask == null)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Task not found");
            }

            if (parentTask.CustomerId != customerId)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Not authorized");
            }

            if (parentTask.Status != ServiceTaskStatus.Incomplete)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Can only extend incomplete tasks");
            }

            // Create extended task
            var extendedTask = new ServiceTask
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = parentTask.Category,
                Status = ServiceTaskStatus.Assigned,
                CustomerId = customerId,
                AssignedWorkerId = parentTask.AssignedWorkerId,
                Address = parentTask.Address,
                City = parentTask.City,
                ZipCode = parentTask.ZipCode,
                Latitude = parentTask.Latitude,
                Longitude = parentTask.Longitude,
                EstimatedBudget = dto.EstimatedBudget,
                PreferredDate = dto.PreferredDate,
                PreferredTimeSlot = dto.PreferredTimeSlot,
                Images = dto.Images != null ? JsonSerializer.Serialize(dto.Images) : null,
                ParentTaskId = taskId,
                AssignedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            // Update parent task status
            parentTask.Status = ServiceTaskStatus.Extended;
            parentTask.UpdatedAt = DateTime.UtcNow;

            // Update worker's current task
            if (parentTask.AssignedWorker != null)
            {
                parentTask.AssignedWorker.CurrentTaskId = extendedTask.Id;
                parentTask.AssignedWorker.UpdatedAt = DateTime.UtcNow;
            }

            _context.ServiceTasks.Add(extendedTask);
            await _context.SaveChangesAsync();

            // Update worker's current task ID after saving
            if (parentTask.AssignedWorker != null)
            {
                parentTask.AssignedWorker.CurrentTaskId = extendedTask.Id;
                await _context.SaveChangesAsync();
            }

            return await GetByIdAsync(extendedTask.Id);
        }

        public async Task<ApiResponse<ServiceTaskDto>> MarkIncompleteAsync(int taskId, int customerId, string reason)
        {
            var task = await _context.ServiceTasks.FindAsync(taskId);
            if (task == null)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Task not found");
            }

            if (task.CustomerId != customerId)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Not authorized");
            }

            if (task.Status != ServiceTaskStatus.InProgress)
            {
                return ApiResponse<ServiceTaskDto>.ErrorResponse("Can only mark in-progress tasks as incomplete");
            }

            task.Status = ServiceTaskStatus.Incomplete;
            task.Notes = reason;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return await GetByIdAsync(task.Id);
        }

        private (bool Success, string Message) ValidateStatusTransition(ServiceTask task, ServiceTaskStatus newStatus, int userId)
        {
            var isCustomer = task.CustomerId == userId;
            var isWorker = task.AssignedWorker?.UserId == userId;

            // Define valid transitions
            var validTransitions = new Dictionary<ServiceTaskStatus, List<ServiceTaskStatus>>
            {
                { ServiceTaskStatus.Open, new List<ServiceTaskStatus> { ServiceTaskStatus.Cancelled } },
                { ServiceTaskStatus.Bidded, new List<ServiceTaskStatus> { ServiceTaskStatus.Assigned, ServiceTaskStatus.Cancelled } },
                { ServiceTaskStatus.Assigned, new List<ServiceTaskStatus> { ServiceTaskStatus.InProgress, ServiceTaskStatus.Cancelled } },
                { ServiceTaskStatus.InProgress, new List<ServiceTaskStatus> { ServiceTaskStatus.Completed, ServiceTaskStatus.Incomplete } },
                { ServiceTaskStatus.Incomplete, new List<ServiceTaskStatus> { ServiceTaskStatus.Extended } }
            };

            if (!validTransitions.ContainsKey(task.Status) || !validTransitions[task.Status].Contains(newStatus))
            {
                return (false, $"Cannot transition from {task.Status} to {newStatus}");
            }

            // Authorization checks
            if (newStatus == ServiceTaskStatus.InProgress && !isWorker)
            {
                return (false, "Only the assigned worker can start the task");
            }

            if (newStatus == ServiceTaskStatus.Completed && !isWorker)
            {
                return (false, "Only the assigned worker can complete the task");
            }

            if (newStatus == ServiceTaskStatus.Incomplete && !isCustomer)
            {
                return (false, "Only the customer can mark a task as incomplete");
            }

            if (newStatus == ServiceTaskStatus.Cancelled && !isCustomer)
            {
                return (false, "Only the customer can cancel a task");
            }

            return (true, "Valid");
        }

        private static ServiceTaskDto MapToDto(ServiceTask task)
        {
            return new ServiceTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Category = task.Category,
                CategoryName = task.Category.ToString(),
                Status = task.Status,
                StatusName = task.Status.ToString(),
                CustomerId = task.CustomerId,
                CustomerName = task.Customer?.FullName ?? "",
                CustomerPhone = task.Customer?.Phone,
                AssignedWorkerId = task.AssignedWorkerId,
                AssignedWorkerName = task.AssignedWorker?.User?.FullName,
                WorkerRating = task.AssignedWorker?.AverageRating,
                Address = task.Address,
                City = task.City,
                ZipCode = task.ZipCode,
                Latitude = task.Latitude,
                Longitude = task.Longitude,
                EstimatedBudget = task.EstimatedBudget,
                FinalPrice = task.FinalPrice,
                PreferredDate = task.PreferredDate,
                PreferredTimeSlot = task.PreferredTimeSlot,
                CreatedAt = task.CreatedAt,
                AssignedAt = task.AssignedAt,
                StartedAt = task.StartedAt,
                CompletedAt = task.CompletedAt,
                Images = !string.IsNullOrEmpty(task.Images) 
                    ? JsonSerializer.Deserialize<List<string>>(task.Images) 
                    : null,
                Notes = task.Notes,
                BidCount = task.Bids?.Count ?? 0,
                LowestBid = task.Bids?.Any() == true ? task.Bids.Min(b => b.Amount) : null,
                ParentTaskId = task.ParentTaskId
            };
        }

        private static TaskListDto MapToListDto(ServiceTask task)
        {
            return new TaskListDto
            {
                Id = task.Id,
                Title = task.Title,
                Category = task.Category,
                CategoryName = task.Category.ToString(),
                Status = task.Status,
                StatusName = task.Status.ToString(),
                City = task.City,
                EstimatedBudget = task.EstimatedBudget,
                PreferredDate = task.PreferredDate,
                CreatedAt = task.CreatedAt,
                BidCount = task.Bids?.Count ?? 0,
                LowestBid = task.Bids?.Any() == true ? task.Bids.Min(b => b.Amount) : null
            };
        }

        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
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
