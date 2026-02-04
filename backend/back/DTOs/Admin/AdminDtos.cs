using back.Models.Enums;

namespace back.DTOs.Admin
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalWorkers { get; set; }
        public int ActiveWorkers { get; set; }
        public int TotalTasks { get; set; }
        public int OpenTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingComplaints { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
    }

    public class UserManagementDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public bool IsEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? TaskCount { get; set; }
        public int? ComplaintCount { get; set; }
    }

    public class SuspendUserDto
    {
        public int UserId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class ServiceCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconUrl { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateServiceCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconUrl { get; set; }
    }

    public class ReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TasksCreated { get; set; }
        public int TasksCompleted { get; set; }
        public decimal Revenue { get; set; }
        public int NewUsers { get; set; }
        public int NewWorkers { get; set; }
        public List<CategoryReportDto> CategoryBreakdown { get; set; } = new();
    }

    public class CategoryReportDto
    {
        public ServiceCategory Category { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
