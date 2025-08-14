using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly MyContext _context;

        public SubscriptionRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<bool> CanUserCreatePlan(string userId)
        {
            var planCount = await _context.ReadingPlans.CountAsync(p => p.UserId == userId);
            var subscription = await _context.UserSubscriptions.FirstOrDefaultAsync(s => s.UserId == userId);
            bool hasValidSub = subscription != null
            && subscription.IsSubscribed
            && subscription.ExpiryDate > DateTime.UtcNow;
            if (hasValidSub)
                return true;
            return planCount < 2;
        }
        public async Task<bool> CanAccessLiveCoaching(string userId)
        {
            var subscription = await _context.UserSubscriptions.FirstOrDefaultAsync(s => s.UserId == userId);

            var hasvalidsub =  subscription != null
                && subscription.SubscriptionType == SubscriptionType.FullAccess
                && subscription.ExpiryDate > DateTime.UtcNow;
            return hasvalidsub;
        }
        public async Task<UserSubscription> GetSubscriptionByUserIdAsync(string userId)
        {
            return await _context.UserSubscriptions.FirstOrDefaultAsync(x => x.UserId == userId);
        }
        public async Task AddAsync(UserSubscription subscription)
        {
            await _context.UserSubscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(UserSubscription subscription)
        {
            _context.UserSubscriptions.Update(subscription);
            _context.SaveChanges();
        }
        public async Task DeleteAsync(UserSubscription subscription)
        {
            _context.UserSubscriptions.Remove(subscription);
             _context.SaveChanges();
        }

    }
}
