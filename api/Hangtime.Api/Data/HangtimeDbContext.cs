using Hangtime.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Hangtime.Api.Data
{
	public class HangtimeDbContext : DbContext
	{
		public HangtimeDbContext(DbContextOptions<HangtimeDbContext> options) : base(options) { }

		public DbSet<User> Users { get; set; }
		public DbSet<Plan> Plans { get; set; }
		public DbSet<Event> Events { get; set; }
		public DbSet<Invite> Invites { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Invite>()
				.HasIndex(i => new { i.PlanId, i.UserId })
				.IsUnique();

			modelBuilder.Entity<Plan>()
				.HasOne(p => p.Organizer)
				.WithMany(u => u.OrganizedPlans)
				.HasForeignKey(p => p.OrganizerId);
		}
	}
}