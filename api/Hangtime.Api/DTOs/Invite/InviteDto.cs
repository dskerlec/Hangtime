namespace Hangtime.Api.DTOs.Invite
{
    public class InviteDto
    {
        public int InviteId { get; set; }
        public int PlanId { get; set; }
        public string? PlanName { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string InviteStatus { get; set; } = "Invited";
    }
}
