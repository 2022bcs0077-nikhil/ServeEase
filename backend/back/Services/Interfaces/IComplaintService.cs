using back.DTOs.Common;
using back.DTOs.Complaint;
using back.Models.Enums;

namespace back.Services.Interfaces
{
    public interface IComplaintService
    {
        Task<ApiResponse<ComplaintDto>> GetByIdAsync(int id);
        Task<ApiResponse<ComplaintDto>> CreateAsync(int filedById, CreateComplaintDto dto);
        Task<ApiResponse<PagedResponse<ComplaintListDto>>> GetUserComplaintsAsync(int userId, int page, int pageSize);
        Task<ApiResponse<PagedResponse<ComplaintListDto>>> GetAllComplaintsAsync(ComplaintStatus? status, int page, int pageSize);
        Task<ApiResponse<ComplaintDto>> ResolveAsync(int adminId, ResolveComplaintDto dto);
    }
}
