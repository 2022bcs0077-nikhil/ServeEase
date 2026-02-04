using back.DTOs.Common;
using back.DTOs.Worker;

namespace back.Services.Interfaces
{
    public interface IWorkerService
    {
        Task<ApiResponse<WorkerProfileDto>> GetByIdAsync(int id);
        Task<ApiResponse<WorkerProfileDto>> GetByUserIdAsync(int userId);
        Task<ApiResponse<WorkerProfileDto>> CreateProfileAsync(int userId, CreateWorkerProfileDto dto);
        Task<ApiResponse<WorkerProfileDto>> UpdateProfileAsync(int userId, UpdateWorkerProfileDto dto);
        Task<ApiResponse<PagedResponse<WorkerListDto>>> SearchAsync(WorkerSearchDto searchDto);
        Task<ApiResponse<PagedResponse<WorkerListDto>>> GetNearbyWorkersAsync(double latitude, double longitude, double radiusKm, int page, int pageSize);
        Task<ApiResponse<bool>> SetAvailabilityAsync(int userId, bool isAvailable);
    }
}
