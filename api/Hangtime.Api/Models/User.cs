namespace Hangtime.Api.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }

        public ICollection<Plan> OrganizedPlans { get; set; } = new List<Plan>();
        public ICollection<Invite> Invites { get; set; } = new List<Invite>();
    }
}