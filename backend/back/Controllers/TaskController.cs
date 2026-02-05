using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using back.DTOs.Task;
using back.Models.Enums;
using back.Services.Interfaces;

namespace back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _taskService.GetByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _taskService.CreateAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            var result = await _taskService.UpdateAsync(id, GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskService.DeleteAsync(id, GetUserId());
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("customer")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCustomerTasks(
            [FromQuery] ServiceTaskStatus? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _taskService.GetCustomerTasksAsync(GetUserId(), status, page, pageSize);
            return Ok(result);
        }

        [HttpGet("worker")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetWorkerTasks(
            [FromQuery] ServiceTaskStatus? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _taskService.GetWorkerTasksAsync(GetUserId(), status, page, pageSize);
            return Ok(result);
        }

        [HttpGet("worker/assigned")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetAssignedTasks(
            [FromQuery] ServiceTaskStatus? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _taskService.GetAssignedTasksAsync(GetUserId(), status, page, pageSize);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] TaskSearchDto searchDto)
        {
            var result = await _taskService.SearchTasksAsync(searchDto);
            return Ok(result);
        }

        [HttpGet("nearby")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetNearbyOpenTasks(
            [FromQuery] double latitude,
            [FromQuery] double longitude,
            [FromQuery] double radiusKm = 10,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _taskService.GetNearbyOpenTasksAsync(GetUserId(), latitude, longitude, radiusKm, page, pageSize);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
        {
            var result = await _taskService.UpdateStatusAsync(id, GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("{id}/extend")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ExtendTask(int id, [FromBody] ExtendTaskDto dto)
        {
            var result = await _taskService.ExtendTaskAsync(id, GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("{id}/incomplete")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MarkIncomplete(int id, [FromBody] string reason)
        {
            var result = await _taskService.MarkIncompleteAsync(id, GetUserId(), reason);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
