using Hangtime.Api.Models;
using Hangtime.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hangtime.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlansController : ControllerBase
    {
        private readonly IPlansService _plansService;

        public PlansController(IPlansService plansService)
        {
            _plansService = plansService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _plansService.GetAllAsync();
            return Ok(plans);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlan(int id)
        {
            var plan = await _plansService.GetByIdAsync(id);
            return plan == null ? NotFound() : Ok(plan);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlan(Plan plan)
        {
            var created = await _plansService.CreateAsync(plan);
            return CreatedAtAction(nameof(GetPlan), new { id = created.PlanId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlan(int id, Plan plan)
        {
            if (id != plan.PlanId)
                return BadRequest();

            var success = await _plansService.UpdateAsync(plan);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlan(int id)
        {
            var success = await _plansService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
