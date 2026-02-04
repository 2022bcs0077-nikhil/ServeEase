using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using back.Models.Enums;

namespace back.Models.Entities
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TaskId { get; set; }

        [ForeignKey(nameof(TaskId))]
        public virtual ServiceTask Task { get; set; } = null!;

        [Required]
        public int FiledById { get; set; }

        [ForeignKey(nameof(FiledById))]
        public virtual User FiledBy { get; set; } = null!;

        [Required]
        public int AgainstId { get; set; }

        [ForeignKey(nameof(AgainstId))]
        public virtual User Against { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;

        public string? Evidence { get; set; } // JSON array of image/document URLs

        // Admin resolution
        public int? ResolvedById { get; set; }

        [ForeignKey(nameof(ResolvedById))]
        public virtual User? ResolvedBy { get; set; }

        [MaxLength(2000)]
        public string? Resolution { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }
}
