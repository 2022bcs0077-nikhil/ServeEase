using back.DTOs.Common;
using back.DTOs.User;

namespace back.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<UserDto>> GetByIdAsync(int id);
        Task<ApiResponse<UserDto>> GetCurrentUserAsync(int userId);
        Task<ApiResponse<UserDto>> UpdateAsync(int userId, UpdateUserDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int userId);
        Task<ApiResponse<PagedResponse<UserListDto>>> GetAllAsync(int page, int pageSize);
    }
}
