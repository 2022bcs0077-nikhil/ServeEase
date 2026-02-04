using back.DTOs.Common;
using back.DTOs.Review;

namespace back.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ApiResponse<ReviewDto>> GetByIdAsync(int id);
        Task<ApiResponse<ReviewDto>> CreateAsync(int reviewerId, CreateReviewDto dto);
        Task<ApiResponse<PagedResponse<ReviewListDto>>> GetWorkerReviewsAsync(int workerUserId, int page, int pageSize);
        Task<ApiResponse<PagedResponse<ReviewListDto>>> GetTaskReviewsAsync(int taskId, int page, int pageSize);
        Task<ApiResponse<ReviewSummaryDto>> GetWorkerReviewSummaryAsync(int workerUserId);
        Task<ApiResponse<bool>> DeleteAsync(int reviewId, int adminId);
    }
}
