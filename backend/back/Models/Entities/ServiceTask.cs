using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using back.Models.Enums;

namespace back.Models.Entities
{
    public class ServiceTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public ServiceCategory Category { get; set; }

        [Required]
        public ServiceTaskStatus Status { get; set; } = ServiceTaskStatus.Open;

        // Customer who posted the task
        [Required]
        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual User Customer { get; set; } = null!;

        // Assigned worker (null until assigned)
        public int? AssignedWorkerId { get; set; }

        [ForeignKey(nameof(AssignedWorkerId))]
        public virtual WorkerProfile? AssignedWorker { get; set; }

        // Location
        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(10)]
        public string ZipCode { get; set; } = string.Empty;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Pricing
        public decimal? EstimatedBudget { get; set; }
        public decimal? FinalPrice { get; set; }

        // Scheduling
        public DateTime? PreferredDate { get; set; }
        public string? PreferredTimeSlot { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        // Additional details
        public string? Images { get; set; } // JSON array of image URLs
        public string? Notes { get; set; }

        // For incomplete/extended tasks
        public int? ParentTaskId { get; set; }

        [ForeignKey(nameof(ParentTaskId))]
        public virtual ServiceTask? ParentTask { get; set; }

        public virtual ICollection<ServiceTask> ExtendedTasks { get; set; } = new List<ServiceTask>();

        // Navigation properties
        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}
