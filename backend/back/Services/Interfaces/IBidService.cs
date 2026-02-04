using back.DTOs.Bid;
using back.DTOs.Common;

namespace back.Services.Interfaces
{
    public interface IBidService
    {
        Task<ApiResponse<BidDto>> GetByIdAsync(int id);
        Task<ApiResponse<BidDto>> CreateAsync(int workerUserId, CreateBidDto dto);
        Task<ApiResponse<BidDto>> UpdateAsync(int bidId, int workerUserId, UpdateBidDto dto);
        Task<ApiResponse<bool>> WithdrawAsync(int bidId, int workerUserId);
        Task<ApiResponse<PagedResponse<BidDto>>> GetTaskBidsAsync(int taskId, int page, int pageSize);
        Task<ApiResponse<PagedResponse<BidListDto>>> GetWorkerBidsAsync(int workerUserId, int page, int pageSize);
        Task<ApiResponse<BidDto>> AcceptBidAsync(int bidId, int customerId);
        Task<ApiResponse<bool>> RejectBidAsync(int bidId, int customerId);
    }
}
