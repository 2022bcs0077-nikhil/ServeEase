using Microsoft.EntityFrameworkCore;
using back.Data;
using back.DTOs.Common;
using back.DTOs.User;
using back.Services.Interfaces;

namespace back.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ServEaseDbContext _context;

        public UserService(ServEaseDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            return ApiResponse<UserDto>.SuccessResponse(MapToDto(user));
        }

        public async Task<ApiResponse<UserDto>> GetCurrentUserAsync(int userId)
        {
            return await GetByIdAsync(userId);
        }

        public async Task<ApiResponse<UserDto>> UpdateAsync(int userId, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            if (dto.FirstName != null) user.FirstName = dto.FirstName;
            if (dto.LastName != null) user.LastName = dto.LastName;
            if (dto.Phone != null)
            {
                // Check if phone is unique
                if (await _context.Users.AnyAsync(u => u.Phone == dto.Phone && u.Id != userId))
                {
                    return ApiResponse<UserDto>.ErrorResponse("Phone number already in use");
                }
                user.Phone = dto.Phone;
            }
            if (dto.Address != null) user.Address = dto.Address;
            if (dto.City != null) user.City = dto.City;
            if (dto.ZipCode != null) user.ZipCode = dto.ZipCode;
            if (dto.Latitude.HasValue) user.Latitude = dto.Latitude;
            if (dto.Longitude.HasValue) user.Longitude = dto.Longitude;
            if (dto.ProfileImageUrl != null) user.ProfileImageUrl = dto.ProfileImageUrl;

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<UserDto>.SuccessResponse(MapToDto(user), "Profile updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResponse("User not found");
            }

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Account deactivated successfully");
        }

        public async Task<ApiResponse<PagedResponse<UserListDto>>> GetAllAsync(int page, int pageSize)
        {
            var query = _context.Users.AsQueryable();

            var totalCount = await query.CountAsync();
            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    FullName = u.FirstName + " " + u.LastName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return ApiResponse<PagedResponse<UserListDto>>.SuccessResponse(new PagedResponse<UserListDto>
            {
                Items = users,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        private static UserDto MapToDto(Models.Entities.User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                City = user.City,
                ZipCode = user.ZipCode,
                Latitude = user.Latitude,
                Longitude = user.Longitude,
                Role = user.Role,
                IsActive = user.IsActive,
                IsEmailVerified = user.IsEmailVerified,
                ProfileImageUrl = user.ProfileImageUrl,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
