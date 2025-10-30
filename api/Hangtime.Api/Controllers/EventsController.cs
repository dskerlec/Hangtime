using Hangtime.Api.Models;
using Hangtime.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hangtime.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }

        [HttpGet("{eventId}")]
        public async Task<IActionResult> GetEventById(int eventId)
        {
            var evt = await _eventService.GetEventByIdAsync(eventId);
            return evt == null ? NotFound() : Ok(evt);
        }

        [HttpGet("plan/{planId}")]
        public async Task<IActionResult> GetEventsByPlanId(int planId)
        {
            var events = await _eventService.GetEventsByPlanIdAsync(planId);
            return Ok(events);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(Event newEvent)
        {
            var created = await _eventService.CreateEventAsync(newEvent);
            return CreatedAtAction(nameof(GetEventById), new { eventId = created.EventId }, created);
        }

        [HttpPut("{eventId}")]
        public async Task<IActionResult> UpdateEvent(int eventId, Event updatedEvent)
        {
            var evt = await _eventService.UpdateEventAsync(eventId, updatedEvent);
            return evt == null ? NotFound() : Ok(evt);
        }

        [HttpDelete("{eventId}")]
        public async Task<IActionResult> DeleteEvent(int eventId)
        {
            var success = await _eventService.DeleteEventAsync(eventId);
            return success ? NoContent() : NotFound();
        }
    }
}
