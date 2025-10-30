using Hangtime.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Hangtime.Api.Data
{
    public static class SeedData
    {
        public static void Initialize(HangtimeDbContext context)
        {
            if (context.Users.Any()) return; // already seeded

            var users = new[]
            {
                new User { UserId = 1, UserName = "dalton", Email = "dalton@example.com" },
                new User { UserId = 2, UserName = "emily", Email = "emily@example.com" },
                new User { UserId = 3, UserName = "josh", Email = "josh@example.com" },
            };

            var plans = new[]
            {
                new Plan { PlanId = 1, PlanName = "Weekend Golf Trip", PlanDescription = "Round at Pine Hills", OrganizerId = 1 },
                new Plan { PlanId = 2, PlanName = "Taco Tuesday", PlanDescription = "Dinner downtown", OrganizerId = 2 },
            };

            var events = new[]
            {
                new Event { EventId = 1, EventName = "Tee Time", EventDescription = "18 holes, 8:30 AM", Location = "Pine Hills Country Club", StartTime = new DateTime(2025,10,25,8,30,0, DateTimeKind.Utc), Price = 60.00M, PlanId = 1 },
                new Event { EventId = 2, EventName = "After Party", EventDescription = "Drinks after golf", Location = "The Green Bar", StartTime = new DateTime(2025,10,25,14,0,0, DateTimeKind.Utc), Price = 0.00M, PlanId = 1 },
                new Event { EventId = 3, EventName = "Taco Feast", EventDescription = "All-you-can-eat tacos", Location = "Cantina Feliz", StartTime = new DateTime(2025,10,22,19,0,0, DateTimeKind.Utc), Price = 25.00M, PlanId = 2 },
            };

            var invites = new[]
            {
                new Invite { InviteId = 1, PlanId = 1, UserId = 1, InviteStatus = "Accepted" },
                new Invite { InviteId = 2, PlanId = 1, UserId = 2, InviteStatus = "Pending" },
                new Invite { InviteId = 3, PlanId = 1, UserId = 3, InviteStatus = "Declined" },
                new Invite { InviteId = 4, PlanId = 2, UserId = 1, InviteStatus = "Accepted" },
                new Invite { InviteId = 5, PlanId = 2, UserId = 3, InviteStatus = "Accepted" },
            };

            context.Users.AddRange(users);
            context.Plans.AddRange(plans);
            context.Events.AddRange(events);
            context.Invites.AddRange(invites);
            context.SaveChanges();
        }
    }
}
