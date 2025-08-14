using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class ReadingPlanRepository : IReadingPlanRepository
    {
        private readonly MyContext _context;

        public ReadingPlanRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<ReadingPlans> GetByIdAsync(string id)
        {
            return await _context.ReadingPlans.FindAsync(id);
        }
        public async Task<List<ReadingPlans>> GetReadingPlans(string userId)
        {
            return await _context.ReadingPlans.Where(x => x.UserId == userId).ToListAsync();
        }
        public async Task AddReadingPlanAsync(ReadingPlans readingPlan)
        {
            await _context.ReadingPlans.AddAsync(readingPlan);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteReadingPlanAsync(string Id, string userId)
        {
            var results = await GetReadingPlans(userId);
            var plan = results.FirstOrDefault(x => x.Id == Id);
            if (plan != null)
            {
                _context.ReadingPlans.Remove(plan);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<ReadingPlanDay> GetPlan(string userId, string planId,int planDayId)
        {
            var plan = await _context.ReadingPlans
                .Include(x => x.PlanDays).FirstOrDefaultAsync(x => x.UserId == userId && x.Id == planId);
            var output = plan.PlanDays.FirstOrDefault(x => x.Id == planDayId);
            return output;
        }
        public async Task<ReadingPlanDay> GetDailyPlan(string userId, string planId)
        {
            var plan = await _context.ReadingPlans
                .Include(x => x.PlanDays).FirstOrDefaultAsync(x => x.UserId == userId && x.Id == planId );
            var output = plan.PlanDays.FirstOrDefault(x => x.Date.Date == DateTime.Now.Date);
            return output;
        }
        public async Task<ReadingPlans> GetLatestPlan(string userId)
        {
            var plan = await _context.ReadingPlans
            .Include(p => p.PlanDays)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.StartDate)
            .FirstOrDefaultAsync();
            return plan;
        }
        public async Task<ReadingPlans> GetPlanByTitle(string title, string userId)
        {
            var response = await _context.ReadingPlans.FirstOrDefaultAsync(x => x.Title == title && x.UserId == userId);
            return response;
        }
        public async Task<List<ReadingPlanDay>> GetMissedPlans(string userId)
        {
            var pastDays = await _context.ReadingPlanDays
            .Where(p => p.Date < DateTime.UtcNow.Date)
            .Include(p => p.ReadingPlan)
            .ToListAsync();

                var readIds = await _context.ReadPlans
                    .Where(r => r.UserId == userId)
                    .Select(r => r.ReadingPlanDayId)
                    .ToListAsync();

                var missed = pastDays
                    .Where(p => !readIds.Contains(p.Id))
                    .OrderBy(p => p.Date)
                    .ToList();

            return missed;
        }
        public async Task<List<ReadingPlans>> GetAllPlans(string userId)
        {
            var plans = await _context.ReadingPlans
           .Include(p => p.PlanDays)
           .Where(p => p.UserId == userId)
           .ToListAsync();
            return plans;
        }
        public async Task AddReadPlans(ReadPlan plan)
        {
            await _context.ReadPlans.AddAsync(plan);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> AlreadyExist(string userId, int planDayId)
        {
            return await _context.ReadPlans
                .AnyAsync(r => r.UserId == userId && r.ReadingPlanDayId == planDayId);
        }
        public async Task<List<ReadPlan>> GetReadPlans(string userId)
        {
            var response = await _context.ReadPlans.Where(x=> x.UserId == userId).ToListAsync();
            return response;
        }
    }
}
