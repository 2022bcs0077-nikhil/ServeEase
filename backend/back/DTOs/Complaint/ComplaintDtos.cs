using System.ComponentModel.DataAnnotations;
using back.Models.Enums;

namespace back.DTOs.Complaint
{
    public class ComplaintDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int FiledById { get; set; }
        public string FiledByName { get; set; } = string.Empty;
        public UserRole FiledByRole { get; set; }
        public int AgainstId { get; set; }
        public string AgainstName { get; set; } = string.Empty;
        public UserRole AgainstRole { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ComplaintStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public List<string>? Evidence { get; set; }
        public int? ResolvedById { get; set; }
        public string? ResolvedByName { get; set; }
        public string? Resolution { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class CreateComplaintDto
    {
        [Required]
        public int TaskId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        public List<string>? Evidence { get; set; }
    }

    public class ResolveComplaintDto
    {
        [Required]
        public int ComplaintId { get; set; }

        [Required]
        public ComplaintStatus Status { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Resolution { get; set; } = string.Empty;

        public bool SuspendUser { get; set; } = false;
    }

    public class ComplaintListDto
    {
        public int Id { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string FiledByName { get; set; } = string.Empty;
        public string AgainstName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public ComplaintStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
