using back.DTOs.Common;
using back.DTOs.Payment;

namespace back.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<ApiResponse<PaymentDto>> GetByIdAsync(int id);
        Task<ApiResponse<PaymentDto>> CreateAsync(int customerId, CreatePaymentDto dto);
        Task<ApiResponse<PaymentDto>> ProcessPaymentAsync(int paymentId, ProcessPaymentDto dto);
        Task<ApiResponse<PagedResponse<PaymentListDto>>> GetCustomerPaymentsAsync(int customerId, int page, int pageSize);
        Task<ApiResponse<PagedResponse<PaymentListDto>>> GetWorkerPaymentsAsync(int workerUserId, int page, int pageSize);
        Task<ApiResponse<PaymentSummaryDto>> GetWorkerPaymentSummaryAsync(int workerUserId);
        Task<ApiResponse<bool>> RefundPaymentAsync(int paymentId, int adminId);
    }
}
