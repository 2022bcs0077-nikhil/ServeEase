using System.ComponentModel.DataAnnotations;
using back.Models.Enums;

namespace back.DTOs.Worker
{
    public class WorkerProfileDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public WorkerStatus Status { get; set; }
        public List<ServiceCategory> ServiceCategories { get; set; } = new();
        public int ExperienceYears { get; set; }
        public decimal HourlyRate { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedTasks { get; set; }
        public double? ServiceRadius { get; set; }
        public bool IsVerified { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? City { get; set; }
        public int? CurrentTaskId { get; set; }
    }

    public class CreateWorkerProfileDto
    {
        [MaxLength(1000)]
        public string? Bio { get; set; }

        [Required]
        public List<ServiceCategory> ServiceCategories { get; set; } = new();

        public int ExperienceYears { get; set; } = 0;

        [Range(0, 10000)]
        public decimal HourlyRate { get; set; } = 0;

        [Range(1, 100)]
        public double ServiceRadius { get; set; } = 10;
    }

    public class UpdateWorkerProfileDto
    {
        public string? Bio { get; set; }
        public List<ServiceCategory>? ServiceCategories { get; set; }
        public int? ExperienceYears { get; set; }
        public decimal? HourlyRate { get; set; }
        public double? ServiceRadius { get; set; }
    }

    public class WorkerListDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public List<ServiceCategory> ServiceCategories { get; set; } = new();
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedTasks { get; set; }
        public decimal HourlyRate { get; set; }
        public bool IsVerified { get; set; }
        public WorkerStatus Status { get; set; }
        public string? City { get; set; }
        public double? Distance { get; set; }
    }

    public class WorkerSearchDto
    {
        public ServiceCategory? Category { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? RadiusKm { get; set; }
        public double? MinRating { get; set; }
        public bool? IsVerified { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
