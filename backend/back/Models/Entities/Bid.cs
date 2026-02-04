using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using back.Models.Enums;

namespace back.Models.Entities
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TaskId { get; set; }

        [ForeignKey(nameof(TaskId))]
        public virtual ServiceTask Task { get; set; } = null!;

        [Required]
        public int WorkerId { get; set; }

        [ForeignKey(nameof(WorkerId))]
        public virtual WorkerProfile Worker { get; set; } = null!;

        [Required]
        public int WorkerUserId { get; set; }

        [ForeignKey(nameof(WorkerUserId))]
        public virtual User WorkerUser { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(1000)]
        public string? Proposal { get; set; }

        public int EstimatedHours { get; set; }

        [Required]
        public BidStatus Status { get; set; } = BidStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public DateTime? AcceptedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
    }
}
