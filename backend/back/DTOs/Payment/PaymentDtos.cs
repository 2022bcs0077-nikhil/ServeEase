using System.ComponentModel.DataAnnotations;
using back.Models.Enums;

namespace back.DTOs.Payment
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int WorkerId { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal PlatformFee { get; set; }
        public decimal WorkerAmount { get; set; }
        public PaymentStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public string? TransactionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class CreatePaymentDto
    {
        [Required]
        public int TaskId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PaymentMethod { get; set; } = string.Empty;

        public string? Notes { get; set; }
    }

    public class ProcessPaymentDto
    {
        [Required]
        public int PaymentId { get; set; }

        public string? TransactionId { get; set; }
    }

    public class PaymentListDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class PaymentSummaryDto
    {
        public decimal TotalEarnings { get; set; }
        public decimal PendingPayments { get; set; }
        public decimal CompletedPayments { get; set; }
        public int TotalTransactions { get; set; }
    }
}
