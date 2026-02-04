using back.DTOs.Auth;
using back.DTOs.Common;

namespace back.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
        Task<ApiResponse<bool>> LogoutAsync(int userId, string refreshToken);
        Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<ApiResponse<bool>> RevokeAllTokensAsync(int userId);
    }
}
