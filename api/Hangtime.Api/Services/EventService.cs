using Hangtime.Api.Data;
using Hangtime.Api.Models;
using Hangtime.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hangtime.Api.Services
{
    public class EventService : IEventService
    {
        private readonly HangtimeDbContext _context;

        public EventService(HangtimeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _context.Events.Include(e => e.Plan).ToListAsync();
        }

        public async Task<Event?> GetEventByIdAsync(int eventId)
        {
            return await _context.Events
                .Include(e => e.Plan)
                .FirstOrDefaultAsync(e => e.EventId == eventId);
        }

        public async Task<IEnumerable<Event>> GetEventsByPlanIdAsync(int planId)
        {
            return await _context.Events
                .Where(e => e.PlanId == planId)
                .Include(e => e.Plan)
                .ToListAsync();
        }

        public async Task<Event> CreateEventAsync(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent;
        }

        public async Task<Event?> UpdateEventAsync(int eventId, Event updatedEvent)
        {
            var existingEvent = await _context.Events.FindAsync(eventId);
            if (existingEvent == null)
                return null;

            existingEvent.EventName = updatedEvent.EventName;
            existingEvent.EventDescription = updatedEvent.EventDescription;
            existingEvent.Location = updatedEvent.Location;
            existingEvent.StartTime = updatedEvent.StartTime;
            existingEvent.Price = updatedEvent.Price;
            existingEvent.PlanId = updatedEvent.PlanId;

            await _context.SaveChangesAsync();
            return existingEvent;
        }

        public async Task<bool> DeleteEventAsync(int eventId)
        {
            var eventToDelete = await _context.Events.FindAsync(eventId);
            if (eventToDelete == null)
                return false;

            _context.Events.Remove(eventToDelete);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
