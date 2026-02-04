using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using back.DTOs.Worker;
using back.Services.Interfaces;

namespace back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkerController : ControllerBase
    {
        private readonly IWorkerService _workerService;

        public WorkerController(IWorkerService workerService)
        {
            _workerService = workerService;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _workerService.GetByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("profile")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await _workerService.GetByUserIdAsync(GetUserId());
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost("profile")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> CreateProfile([FromBody] CreateWorkerProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _workerService.CreateProfileAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("profile")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateWorkerProfileDto dto)
        {
            var result = await _workerService.UpdateProfileAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] WorkerSearchDto searchDto)
        {
            var result = await _workerService.SearchAsync(searchDto);
            return Ok(result);
        }

        [HttpGet("nearby")]
        [AllowAnonymous]
        public async Task<IActionResult> GetNearbyWorkers(
            [FromQuery] double latitude,
            [FromQuery] double longitude,
            [FromQuery] double radiusKm = 10,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _workerService.GetNearbyWorkersAsync(latitude, longitude, radiusKm, page, pageSize);
            return Ok(result);
        }

        [HttpPut("availability")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> SetAvailability([FromBody] bool isAvailable)
        {
            var result = await _workerService.SetAvailabilityAsync(GetUserId(), isAvailable);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
