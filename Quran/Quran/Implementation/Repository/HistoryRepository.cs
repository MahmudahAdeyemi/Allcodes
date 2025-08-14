using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class HistoryRepository : IHistoryRepository
    {
        private readonly MyContext _context;

        public HistoryRepository(MyContext context)
        {
            _context = context;
        }
        public async Task AddHistory(SearchHistory history)
        {
            await _context.SearchHistories.AddAsync(history);
            await _context.SaveChangesAsync();
        }
        public async Task<List<SearchHistory>> GetAllHistory(string userId)
        {
            var response = await _context.SearchHistories.Where(h => h.UserId == userId)
                .OrderByDescending(h => h.SearchedAt)
                .ToListAsync(); ;
            return response;
        }
        public async Task ClearHistory(string userId)
        {
            var all = _context.SearchHistories.Where(h => h.UserId == userId);
            _context.SearchHistories.RemoveRange(all);
            await _context.SaveChangesAsync();
        }
        public async Task<SearchHistory> GetHistoryById(int id)
        {
            var response =_context.SearchHistories.FirstOrDefault(x => x.Id == id);
            return response;
        }
    }
}
