using Microsoft.EntityFrameworkCore;
using back.Data;
using back.DTOs.Common;
using back.DTOs.Payment;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly ServEaseDbContext _context;
        private const decimal PLATFORM_FEE_PERCENTAGE = 0.10m; // 10% platform fee

        public PaymentService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<PaymentDto>> GetByIdAsync(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Task)
                .Include(p => p.Customer)
                .Include(p => p.Worker)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Payment not found");
            }

            return ApiResponse<PaymentDto>.SuccessResponse(MapToDto(payment));
        }

        public async Task<ApiResponse<PaymentDto>> CreateAsync(int customerId, CreatePaymentDto dto)
        {
            var task = await _context.ServiceTasks
                .Include(t => t.AssignedWorker)
                    .ThenInclude(w => w!.User)
                .FirstOrDefaultAsync(t => t.Id == dto.TaskId);

            if (task == null)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Task not found");
            }

            if (task.CustomerId != customerId)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Not authorized to make payment for this task");
            }

            if (task.Status != ServiceTaskStatus.Completed)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Can only make payment for completed tasks");
            }

            if (!task.FinalPrice.HasValue || task.FinalPrice <= 0)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Task has no final price set");
            }

            // Check if payment already exists
            var existingPayment = await _context.Payments
                .FirstOrDefaultAsync(p => p.TaskId == dto.TaskId && p.Status != PaymentStatus.Failed);

            if (existingPayment != null)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Payment already exists for this task");
            }

            var amount = task.FinalPrice.Value;
            var platformFee = amount * PLATFORM_FEE_PERCENTAGE;
            var workerAmount = amount - platformFee;

            var payment = new Payment
            {
                TaskId = dto.TaskId,
                CustomerId = customerId,
                WorkerId = task.AssignedWorker!.UserId,
                Amount = amount,
                PlatformFee = platformFee,
                WorkerAmount = workerAmount,
                Status = PaymentStatus.Pending,
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(payment.Id);
        }

        public async Task<ApiResponse<PaymentDto>> ProcessPaymentAsync(int paymentId, ProcessPaymentDto dto)
        {
            var payment = await _context.Payments
                .Include(p => p.Task)
                .FirstOrDefaultAsync(p => p.Id == paymentId);

            if (payment == null)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Payment not found");
            }

            if (payment.Status != PaymentStatus.Pending)
            {
                return ApiResponse<PaymentDto>.ErrorResponse("Payment is not in pending status");
            }

            // Simulate payment processing
            // In production, integrate with actual payment gateway
            payment.Status = PaymentStatus.Processing;
            payment.ProcessedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Simulate successful payment (in production, this would be async callback from payment gateway)
            payment.Status = PaymentStatus.Completed;
            payment.TransactionId = dto.TransactionId ?? Guid.NewGuid().ToString();
            payment.CompletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetByIdAsync(payment.Id);
        }

        public async Task<ApiResponse<PagedResponse<PaymentListDto>>> GetCustomerPaymentsAsync(int customerId, int page, int pageSize)
        {
            var query = _context.Payments
                .Include(p => p.Task)
                .Where(p => p.CustomerId == customerId)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var payments = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<PaymentListDto>>.SuccessResponse(new PagedResponse<PaymentListDto>
            {
                Items = payments.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PagedResponse<PaymentListDto>>> GetWorkerPaymentsAsync(int workerUserId, int page, int pageSize)
        {
            var query = _context.Payments
                .Include(p => p.Task)
                .Where(p => p.WorkerId == workerUserId)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var payments = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ApiResponse<PagedResponse<PaymentListDto>>.SuccessResponse(new PagedResponse<PaymentListDto>
            {
                Items = payments.Select(MapToListDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ApiResponse<PaymentSummaryDto>> GetWorkerPaymentSummaryAsync(int workerUserId)
        {
            var payments = await _context.Payments
                .Where(p => p.WorkerId == workerUserId)
                .ToListAsync();

            var summary = new PaymentSummaryDto
            {
                TotalEarnings = payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.WorkerAmount),
                PendingPayments = payments.Where(p => p.Status == PaymentStatus.Pending || p.Status == PaymentStatus.Processing).Sum(p => p.WorkerAmount),
                CompletedPayments = payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.WorkerAmount),
                TotalTransactions = payments.Count
            };

            return ApiResponse<PaymentSummaryDto>.SuccessResponse(summary);
        }

        public async Task<ApiResponse<bool>> RefundPaymentAsync(int paymentId, int adminId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null)
            {
                return ApiResponse<bool>.ErrorResponse("Payment not found");
            }

            if (payment.Status != PaymentStatus.Completed)
            {
                return ApiResponse<bool>.ErrorResponse("Can only refund completed payments");
            }

            // Process refund (in production, integrate with payment gateway)
            payment.Status = PaymentStatus.Refunded;
            payment.Notes = $"Refunded by Admin ID: {adminId} on {DateTime.UtcNow}";
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Payment refunded successfully");
        }

        private static PaymentDto MapToDto(Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                TaskId = payment.TaskId,
                TaskTitle = payment.Task?.Title ?? "",
                CustomerId = payment.CustomerId,
                CustomerName = payment.Customer?.FullName ?? "",
                WorkerId = payment.WorkerId,
                WorkerName = payment.Worker?.FullName ?? "",
                Amount = payment.Amount,
                PlatformFee = payment.PlatformFee,
                WorkerAmount = payment.WorkerAmount,
                Status = payment.Status,
                StatusName = payment.Status.ToString(),
                PaymentMethod = payment.PaymentMethod,
                TransactionId = payment.TransactionId,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt
            };
        }

        private static PaymentListDto MapToListDto(Payment payment)
        {
            return new PaymentListDto
            {
                Id = payment.Id,
                TaskId = payment.TaskId,
                TaskTitle = payment.Task?.Title ?? "",
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentMethod = payment.PaymentMethod ?? "",
                CreatedAt = payment.CreatedAt
            };
        }
    }
}
