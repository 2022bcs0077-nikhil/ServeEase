using System.ComponentModel.DataAnnotations;
using back.Models.Enums;

namespace back.DTOs.Bid
{
    public class BidDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int WorkerId { get; set; }
        public int WorkerUserId { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public string? WorkerProfileImage { get; set; }
        public double WorkerRating { get; set; }
        public int WorkerCompletedTasks { get; set; }
        public bool WorkerIsVerified { get; set; }
        public decimal Amount { get; set; }
        public string? Proposal { get; set; }
        public int EstimatedHours { get; set; }
        public BidStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBidDto
    {
        [Required]
        public int TaskId { get; set; }

        [Required]
        [Range(1, 1000000)]
        public decimal Amount { get; set; }

        [MaxLength(1000)]
        public string? Proposal { get; set; }

        [Range(1, 1000)]
        public int EstimatedHours { get; set; } = 1;
    }

    public class UpdateBidDto
    {
        [Range(1, 1000000)]
        public decimal? Amount { get; set; }

        [MaxLength(1000)]
        public string? Proposal { get; set; }

        [Range(1, 1000)]
        public int? EstimatedHours { get; set; }
    }

    public class AcceptBidDto
    {
        [Required]
        public int BidId { get; set; }
    }

    public class BidListDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string WorkerName { get; set; } = string.Empty;
        public double WorkerRating { get; set; }
        public decimal Amount { get; set; }
        public int EstimatedHours { get; set; }
        public BidStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
