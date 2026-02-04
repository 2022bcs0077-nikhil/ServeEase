using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using back.Models.Enums;

namespace back.Models.Entities
{
    public class WorkerProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

        [MaxLength(1000)]
        public string? Bio { get; set; }

        [Required]
        public WorkerStatus Status { get; set; } = WorkerStatus.Available;

        // Worker can have multiple skills/services
        public string ServiceCategories { get; set; } = string.Empty; // Comma-separated ServiceCategory values

        public int ExperienceYears { get; set; } = 0;

        public decimal HourlyRate { get; set; } = 0;

        public double AverageRating { get; set; } = 0;
        public int TotalReviews { get; set; } = 0;
        public int CompletedTasks { get; set; } = 0;

        // Location for nearby task matching
        public double? ServiceRadius { get; set; } = 10; // in kilometers

        public bool IsVerified { get; set; } = false;
        public string? VerificationDocuments { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Current assigned task (worker locking)
        public int? CurrentTaskId { get; set; }

        [ForeignKey(nameof(CurrentTaskId))]
        public virtual ServiceTask? CurrentTask { get; set; }

        // Navigation properties
        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public virtual ICollection<ServiceTask> AssignedTasks { get; set; } = new List<ServiceTask>();
    }
}
