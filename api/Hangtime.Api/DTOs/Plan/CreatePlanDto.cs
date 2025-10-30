namespace Hangtime.Api.DTOs.Plan
{
    public class CreatePlanDto
    {
        public string PlanName { get; set; } = string.Empty;
        public string? PlanDescription { get; set; }
        public int OrganizerId { get; set; }
    }
}
