using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class DailyReadingPlanRepository : IDailyReadingPlanRepository
    {
        private readonly MyContext _context;

        public DailyReadingPlanRepository(MyContext context)
        {
            _context = context;
        }
        public async Task MarkAsRead(int id)
        {
            var day = await _context.ReadingPlanDays.FindAsync(id);
            if (day != null)
            {
                day.IsCompleted = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
