namespace Hangtime.Api.Models
{
    public class Invite
    {
        public int InviteId { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string InviteStatus { get; set; } = "Invited";
    }
}