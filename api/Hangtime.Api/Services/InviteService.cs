using Hangtime.Api.Data;
using Hangtime.Api.Models;
using Hangtime.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hangtime.Api.Services
{
    public class InviteService : IInviteService
    {
        private readonly HangtimeDbContext _context;

        public InviteService(HangtimeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invite>> GetAllAsync()
        {
            return await _context.Invites
                .Include(i => i.Plan)
                .Include(i => i.User)
                .ToListAsync();
        }

        public async Task<Invite?> GetByIdAsync(int id)
        {
            return await _context.Invites
                .Include(i => i.Plan)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.InviteId == id);
        }

        public async Task<IEnumerable<Invite>> GetInvitesByPlanIdAsync(int planId)
        {
            return await _context.Invites
                .Include(i => i.User)
                .Where(i => i.PlanId == planId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invite>> GetInvitesByUserIdAsync(int userId)
        {
            return await _context.Invites
                .Include(i => i.Plan)
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }

        public async Task<Invite?> CreateAsync(Invite invite)
        {
            // Prevent duplicate invites (same Plan + User)
            bool exists = await _context.Invites
                .AnyAsync(i => i.PlanId == invite.PlanId && i.UserId == invite.UserId);

            if (exists)
                return null;

            _context.Invites.Add(invite);
            await _context.SaveChangesAsync();
            return invite;
        }

        public async Task<bool> UpdateAsync(Invite invite)
        {
            if (!_context.Invites.Any(i => i.InviteId == invite.InviteId))
                return false;

            _context.Entry(invite).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var invite = await _context.Invites.FindAsync(id);
            if (invite == null)
                return false;

            _context.Invites.Remove(invite);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
