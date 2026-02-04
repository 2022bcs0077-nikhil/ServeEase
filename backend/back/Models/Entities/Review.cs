using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace back.Models.Entities
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TaskId { get; set; }

        [ForeignKey(nameof(TaskId))]
        public virtual ServiceTask Task { get; set; } = null!;

        [Required]
        public int ReviewerId { get; set; }

        [ForeignKey(nameof(ReviewerId))]
        public virtual User Reviewer { get; set; } = null!;

        [Required]
        public int RevieweeId { get; set; }

        [ForeignKey(nameof(RevieweeId))]
        public virtual User Reviewee { get; set; } = null!;

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public bool IsWorkerReview { get; set; } // true if customer reviewing worker

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public bool IsVisible { get; set; } = true;
    }
}
