namespace Quran.Interfaces.Repository
{
    public interface IDailyReadingPlanRepository
    {
        Task MarkAsRead(int id);
    }
}