using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using back.DTOs.Bid;
using back.Services.Interfaces;

namespace back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BidController : ControllerBase
    {
        private readonly IBidService _bidService;

        public BidController(IBidService bidService)
        {
            _bidService = bidService;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bidService.GetByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> Create([FromBody] CreateBidDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _bidService.CreateAsync(GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBidDto dto)
        {
            var result = await _bidService.UpdateAsync(id, GetUserId(), dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> Withdraw(int id)
        {
            var result = await _bidService.WithdrawAsync(id, GetUserId());
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetTaskBids(
            int taskId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _bidService.GetTaskBidsAsync(taskId, page, pageSize);
            return Ok(result);
        }

        [HttpGet("worker")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetWorkerBids(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _bidService.GetWorkerBidsAsync(GetUserId(), page, pageSize);
            return Ok(result);
        }

        [HttpPost("{id}/accept")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> AcceptBid(int id)
        {
            var result = await _bidService.AcceptBidAsync(id, GetUserId());
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("{id}/reject")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RejectBid(int id)
        {
            var result = await _bidService.RejectBidAsync(id, GetUserId());
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
