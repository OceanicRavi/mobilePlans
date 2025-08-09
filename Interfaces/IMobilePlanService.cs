using TwoDegrees.MobilePlans.API.Models;

namespace TwoDegrees.MobilePlans.API.Interfaces
{
    public interface IMobilePlanService
    {
        Task<IEnumerable<MobilePlan>> GetAllAsync();
        Task<MobilePlan?> GetByIdAsync(int id);
        Task<MobilePlan> AddAsync(MobilePlan mobilePlan);

        Task<bool> UpdateAsync(MobilePlan mobilePlan);
        Task<bool> DeleteAsync(int id);
    }
}
