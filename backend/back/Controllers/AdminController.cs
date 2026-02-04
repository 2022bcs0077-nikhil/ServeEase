using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using back.DTOs.Admin;
using back.Services.Interfaces;

namespace back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var result = await _adminService.GetDashboardStatsAsync();
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? role = null)
        {
            var result = await _adminService.GetUsersAsync(page, pageSize, search, role);
            return Ok(result);
        }

        [HttpPost("users/suspend")]
        public async Task<IActionResult> SuspendUser([FromBody] SuspendUserDto dto)
        {
            var result = await _adminService.SuspendUserAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("users/{userId}/activate")]
        public async Task<IActionResult> ActivateUser(int userId)
        {
            var result = await _adminService.ActivateUserAsync(userId);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("workers/{workerId}/verify")]
        public async Task<IActionResult> VerifyWorker(int workerId)
        {
            var result = await _adminService.VerifyWorkerAsync(workerId);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetServiceCategories()
        {
            var result = await _adminService.GetServiceCategoriesAsync();
            return Ok(result);
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateServiceCategory([FromBody] CreateServiceCategoryDto dto)
        {
            var result = await _adminService.CreateServiceCategoryAsync(dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPut("categories/{id}")]
        public async Task<IActionResult> UpdateServiceCategory(int id, [FromBody] CreateServiceCategoryDto dto)
        {
            var result = await _adminService.UpdateServiceCategoryAsync(id, dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("categories/{id}/toggle")]
        public async Task<IActionResult> ToggleServiceCategory(int id)
        {
            var result = await _adminService.ToggleServiceCategoryAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("reports")]
        public async Task<IActionResult> GetReport(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var result = await _adminService.GetReportAsync(startDate, endDate);
            return Ok(result);
        }
    }
}
