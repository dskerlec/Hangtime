namespace Hangtime.Api.DTOs.Event
{
    public class UpdateEventDto
    {
        public string? EventName { get; set; }
        public string? EventDescription { get; set; }
        public string? Location { get; set; }
        public DateTime? StartTime { get; set; }
        public decimal? Price { get; set; }
    }
}
