using Hangtime.Api.Models;

namespace Hangtime.Api.Services.Interfaces
{
    public interface IInviteService
    {
        Task<IEnumerable<Invite>> GetAllAsync();
        Task<Invite?> GetByIdAsync(int id);
        Task<IEnumerable<Invite>> GetInvitesByPlanIdAsync(int planId);
        Task<IEnumerable<Invite>> GetInvitesByUserIdAsync(int userId);
        Task<Invite?> CreateAsync(Invite invite);
        Task<bool> UpdateAsync(Invite invite);
        Task<bool> DeleteAsync(int id);
    }
}
