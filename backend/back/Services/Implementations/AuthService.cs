using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using back.Data;
using back.DTOs.Auth;
using back.DTOs.Common;
using back.Models.Entities;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ServEaseDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ServEaseDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Email already registered");
            }

            // Check if phone already exists
            if (await _context.Users.AnyAsync(u => u.Phone == dto.Phone))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Phone number already registered");
            }

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Phone = dto.Phone,
                Address = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Role = dto.Role,
                IsActive = true,
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // If registering as a worker, create an empty worker profile
            int? workerProfileId = null;
            if (dto.Role == UserRole.Worker)
            {
                var workerProfile = new WorkerProfile
                {
                    UserId = user.Id,
                    Status = WorkerStatus.Available,
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkerProfiles.Add(workerProfile);
                await _context.SaveChangesAsync();
                workerProfileId = workerProfile.Id;
            }

            var token = GenerateJwtToken(user);
            var refreshToken = await GenerateRefreshToken(user.Id);

            return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                Token = token,
                RefreshToken = refreshToken,
                TokenExpiry = DateTime.UtcNow.AddHours(1),
                WorkerProfileId = workerProfileId
            }, "Registration successful");
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.WorkerProfile)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid email or password");
            }

            if (!user.IsActive)
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Your account has been suspended. Please contact support.");
            }

            var token = GenerateJwtToken(user);
            var refreshToken = await GenerateRefreshToken(user.Id);

            return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                Token = token,
                RefreshToken = refreshToken,
                TokenExpiry = DateTime.UtcNow.AddHours(1),
                WorkerProfileId = user.WorkerProfile?.Id
            }, "Login successful");
        }

        public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .Include(t => t.User)
                .ThenInclude(u => u.WorkerProfile)
                .FirstOrDefaultAsync(t => t.Token == refreshToken);

            if (token == null || !token.IsActive)
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid or expired refresh token");
            }

            // Revoke old token
            token.RevokedAt = DateTime.UtcNow;

            // Generate new tokens
            var newJwtToken = GenerateJwtToken(token.User);
            var newRefreshToken = await GenerateRefreshToken(token.User.Id);
            token.ReplacedByToken = newRefreshToken;

            await _context.SaveChangesAsync();

            return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
            {
                UserId = token.User.Id,
                Email = token.User.Email,
                FullName = token.User.FullName,
                Role = token.User.Role,
                Token = newJwtToken,
                RefreshToken = newRefreshToken,
                TokenExpiry = DateTime.UtcNow.AddHours(1),
                WorkerProfileId = token.User.WorkerProfile?.Id
            }, "Token refreshed successfully");
        }

        public async Task<ApiResponse<bool>> LogoutAsync(int userId, string refreshToken)
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.UserId == userId && t.Token == refreshToken);

            if (token != null)
            {
                token.RevokedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return ApiResponse<bool>.SuccessResponse(true, "Logged out successfully");
        }

        public async Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResponse("User not found");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            {
                return ApiResponse<bool>.ErrorResponse("Current password is incorrect");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Revoke all refresh tokens
            await RevokeAllTokensAsync(userId);

            return ApiResponse<bool>.SuccessResponse(true, "Password changed successfully");
        }

        public async Task<ApiResponse<bool>> RevokeAllTokensAsync(int userId)
        {
            var tokens = await _context.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "All tokens revoked");
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("role_id", ((int)user.Role).ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> GenerateRefreshToken(int userId)
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            var refreshToken = Convert.ToBase64String(randomNumber);

            var token = new RefreshToken
            {
                UserId = userId,
                Token = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync();

            return refreshToken;
        }
    }
}
