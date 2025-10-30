using Hangtime.Api.Data;
using Hangtime.Api.Models;
using Hangtime.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hangtime.Api.Services
{
    public class PlansService : IPlansService
    {
        private readonly HangtimeDbContext _context;

        public PlansService(HangtimeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync()
        {
            return await _context.Plans
                .Include(p => p.Organizer)
                .Include(p => p.Invites)
                .Include(p => p.Events)
                .ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _context.Plans
                .Include(p => p.Organizer)
                .Include(p => p.Invites)
                .Include(p => p.Events)
                .FirstOrDefaultAsync(p => p.PlanId == id);
        }

        public async Task<Plan> CreateAsync(Plan plan)
        {
            _context.Plans.Add(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task<bool> UpdateAsync(Plan plan)
        {
            if (!_context.Plans.Any(p => p.PlanId == plan.PlanId))
                return false;

            _context.Entry(plan).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var plan = await _context.Plans.FindAsync(id);
            if (plan == null)
                return false;

            _context.Plans.Remove(plan);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
