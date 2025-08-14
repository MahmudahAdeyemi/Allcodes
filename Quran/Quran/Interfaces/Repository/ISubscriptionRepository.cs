using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface ISubscriptionRepository
    {
        Task<bool> CanUserCreatePlan(string userId);
        Task<bool> CanAccessLiveCoaching(string userId);
        Task<UserSubscription> GetSubscriptionByUserIdAsync(string userId);
        Task AddAsync(UserSubscription subscription);
        Task UpdateAsync(UserSubscription subscription);
    }
}