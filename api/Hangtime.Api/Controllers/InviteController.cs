using Hangtime.Api.Models;
using Hangtime.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hangtime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InviteController : ControllerBase
    {
        private readonly IInviteService _inviteService;

        public InviteController(IInviteService inviteService)
        {
            _inviteService = inviteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invites = await _inviteService.GetAllAsync();
            return Ok(invites);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvite(int id)
        {
            var invite = await _inviteService.GetByIdAsync(id);
            return invite == null ? NotFound() : Ok(invite);
        }

        [HttpGet("plan/{planId}")]
        public async Task<IActionResult> GetInvitesByPlan(int planId)
        {
            var invites = await _inviteService.GetInvitesByPlanIdAsync(planId);
            return Ok(invites);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetInvitesByUser(int userId)
        {
            var invites = await _inviteService.GetInvitesByUserIdAsync(userId);
            return Ok(invites);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvite(Invite invite)
        {
            var created = await _inviteService.CreateAsync(invite);
            if (created == null)
                return Conflict("Invite already exists for this user and plan.");

            return CreatedAtAction(nameof(GetInvite), new { id = created.InviteId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvite(int id, Invite invite)
        {
            if (id != invite.InviteId)
                return BadRequest();

            var success = await _inviteService.UpdateAsync(invite);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvite(int id)
        {
            var success = await _inviteService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
