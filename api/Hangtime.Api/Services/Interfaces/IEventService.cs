using Hangtime.Api.Models;

namespace Hangtime.Api.Services.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(int eventId);
        Task<IEnumerable<Event>> GetEventsByPlanIdAsync(int planId);
        Task<Event> CreateEventAsync(Event newEvent);
        Task<Event?> UpdateEventAsync(int eventId, Event updatedEvent);
        Task<bool> DeleteEventAsync(int eventId);
    }
}
