using Hangtime.Api.DTOs.Event;
using Hangtime.Api.DTOs.Invite;

namespace Hangtime.Api.DTOs.Plan
{
    public class PlanDetailDto
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string? PlanDescription { get; set; }
        public DateTime CreateDate { get; set; }
        public int OrganizerId { get; set; }
        public string? OrganizerName { get; set; }
        public List<EventDto> Events { get; set; } = [];
        public List<InviteDto> Invites { get; set; } = [];
    }
}
