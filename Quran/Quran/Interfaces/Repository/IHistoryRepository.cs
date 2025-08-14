using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IHistoryRepository
    {
        Task AddHistory(SearchHistory history);
        Task<List<SearchHistory>> GetAllHistory(string userId);
        Task ClearHistory(string userId);
        Task<SearchHistory> GetHistoryById(int id);
    }
}