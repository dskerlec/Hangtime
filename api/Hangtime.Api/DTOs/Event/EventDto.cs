namespace Hangtime.Api.DTOs.Event
{
    public class EventDto
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string? EventDescription { get; set; }
        public string? Location { get; set; }
        public DateTime? StartTime { get; set; }
        public decimal? Price { get; set; }
        public int PlanId { get; set; }
        public string? PlanName { get; set; }
    }
}
