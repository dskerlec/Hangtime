namespace Hangtime.Api.Models
{
    public class Plan
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string? PlanDescription { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public int OrganizerId { get; set; }
        public User Organizer { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();
        public ICollection<Invite> Invites { get; set; } = new List<Invite>();
    }
}