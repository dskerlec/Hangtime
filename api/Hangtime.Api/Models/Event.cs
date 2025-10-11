namespace Hangtime.Api.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public string? EventDescription { get; set; }
        public string? Location { get; set; }
        public DateTime? StartTime { get; set; }
        public decimal? Price { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }
    }
}