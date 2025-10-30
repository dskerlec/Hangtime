using Hangtime.Api.Models;

namespace Hangtime.Api.Services.Interfaces
{
    public interface IPlansService
    {
        Task<IEnumerable<Plan>> GetAllAsync();
        Task<Plan?> GetByIdAsync(int id);
        Task<Plan> CreateAsync(Plan plan);
        Task<bool> UpdateAsync(Plan plan);
        Task<bool> DeleteAsync(int id);
    }
}
