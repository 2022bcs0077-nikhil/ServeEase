using back.DTOs.Common;
using back.DTOs.Task;
using back.Models.Enums;

namespace back.Services.Interfaces
{
    public interface ITaskService
    {
        Task<ApiResponse<ServiceTaskDto>> GetByIdAsync(int id);
        Task<ApiResponse<ServiceTaskDto>> CreateAsync(int customerId, CreateTaskDto dto);
        Task<ApiResponse<ServiceTaskDto>> UpdateAsync(int taskId, int userId, UpdateTaskDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int taskId, int userId);
        Task<ApiResponse<PagedResponse<TaskListDto>>> GetCustomerTasksAsync(int customerId, ServiceTaskStatus? status, int page, int pageSize);
        Task<ApiResponse<PagedResponse<TaskListDto>>> GetWorkerTasksAsync(int workerId, ServiceTaskStatus? status, int page, int pageSize);
        Task<ApiResponse<PagedResponse<TaskListDto>>> GetAssignedTasksAsync(int workerId, ServiceTaskStatus? status, int page, int pageSize);
        Task<ApiResponse<PagedResponse<TaskListDto>>> SearchTasksAsync(TaskSearchDto searchDto);
        Task<ApiResponse<PagedResponse<TaskListDto>>> GetNearbyOpenTasksAsync(int workerId, double latitude, double longitude, double radiusKm, int page, int pageSize);
        Task<ApiResponse<ServiceTaskDto>> UpdateStatusAsync(int taskId, int userId, UpdateTaskStatusDto dto);
        Task<ApiResponse<ServiceTaskDto>> ExtendTaskAsync(int taskId, int customerId, ExtendTaskDto dto);
        Task<ApiResponse<ServiceTaskDto>> MarkIncompleteAsync(int taskId, int customerId, string reason);
    }
}
