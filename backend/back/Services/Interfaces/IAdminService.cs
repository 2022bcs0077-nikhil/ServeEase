using back.DTOs.Admin;
using back.DTOs.Common;

namespace back.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync();
        Task<ApiResponse<PagedResponse<UserManagementDto>>> GetUsersAsync(int page, int pageSize, string? search, string? role);
        Task<ApiResponse<bool>> SuspendUserAsync(int adminId, SuspendUserDto dto);
        Task<ApiResponse<bool>> ActivateUserAsync(int userId);
        Task<ApiResponse<bool>> VerifyWorkerAsync(int workerId);
        Task<ApiResponse<List<ServiceCategoryDto>>> GetServiceCategoriesAsync();
        Task<ApiResponse<ServiceCategoryDto>> CreateServiceCategoryAsync(CreateServiceCategoryDto dto);
        Task<ApiResponse<ServiceCategoryDto>> UpdateServiceCategoryAsync(int id, CreateServiceCategoryDto dto);
        Task<ApiResponse<bool>> ToggleServiceCategoryAsync(int id);
        Task<ApiResponse<ReportDto>> GetReportAsync(DateTime startDate, DateTime endDate);
    }
}
