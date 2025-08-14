using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IReadingPlanRepository
    {
        Task AddReadingPlanAsync(ReadingPlans readingPlan);
        Task DeleteReadingPlanAsync(string Id, string userId);
        Task<ReadingPlans> GetByIdAsync(string id);
        Task<ReadingPlans> GetPlanByTitle(string title, string userId);
        Task<ReadingPlanDay> GetPlan(string userId, string planId, int planDayId);
        Task<List<ReadingPlanDay>> GetMissedPlans(string userId);
        Task<List<ReadingPlans>> GetReadingPlans(string userId);
        Task AddReadPlans(ReadPlan plan);
        Task<bool> AlreadyExist(string userId, int planDayId);
        Task<ReadingPlanDay> GetDailyPlan(string userId, string planId);
        Task<ReadingPlans> GetLatestPlan(string userId);
        Task<List<ReadPlan>> GetReadPlans(string userId);
        Task<List<ReadingPlans>> GetAllPlans(string userId);
    }
}