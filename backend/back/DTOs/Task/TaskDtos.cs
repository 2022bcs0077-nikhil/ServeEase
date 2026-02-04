using System.ComponentModel.DataAnnotations;
using back.Models.Enums;

namespace back.DTOs.Task
{
    public class ServiceTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ServiceCategory Category { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ServiceTaskStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }

        public int? AssignedWorkerId { get; set; }
        public string? AssignedWorkerName { get; set; }
        public double? WorkerRating { get; set; }

        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public decimal? EstimatedBudget { get; set; }
        public decimal? FinalPrice { get; set; }

        public DateTime? PreferredDate { get; set; }
        public string? PreferredTimeSlot { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public List<string>? Images { get; set; }
        public string? Notes { get; set; }

        public int BidCount { get; set; }
        public decimal? LowestBid { get; set; }
        public int? ParentTaskId { get; set; }
    }

    public class CreateTaskDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public ServiceCategory Category { get; set; }

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Range(0, 1000000)]
        public decimal? EstimatedBudget { get; set; }

        public DateTime? PreferredDate { get; set; }
        public string? PreferredTimeSlot { get; set; }

        public List<string>? Images { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public decimal? EstimatedBudget { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string? PreferredTimeSlot { get; set; }
        public List<string>? Images { get; set; }
        public string? Notes { get; set; }
    }

    public class TaskListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public ServiceCategory Category { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ServiceTaskStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public decimal? EstimatedBudget { get; set; }
        public DateTime? PreferredDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BidCount { get; set; }
        public decimal? LowestBid { get; set; }
        public double? Distance { get; set; }
    }

    public class TaskSearchDto
    {
        public ServiceCategory? Category { get; set; }
        public ServiceTaskStatus? Status { get; set; }
        public string? City { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? RadiusKm { get; set; }
        public decimal? MinBudget { get; set; }
        public decimal? MaxBudget { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class ExtendTaskDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        public decimal? EstimatedBudget { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string? PreferredTimeSlot { get; set; }
        public List<string>? Images { get; set; }
    }

    public class UpdateTaskStatusDto
    {
        [Required]
        public ServiceTaskStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}
