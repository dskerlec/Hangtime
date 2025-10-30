namespace Hangtime.Api.DTOs.Plan
{
    public class PlanDto
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string? PlanDescription { get; set; }
        public DateTime CreateDate { get; set; }
        public int OrganizerId { get; set; }
        public string? OrganizerName { get; set; }
    }
}
