
using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IBookmarkedVersesRepository
    {
        Task AddBookmarkAsync(BookmarkedVerses bookmarked);
        Task DeleteBookmarkAsync(string verseKey, string userId);
        Task<BookmarkedVerses> GetByBookmarkedByVerseKeyAsync(string verseKey, string userId);
        Task<BookmarkedVerses> GetByIdAsync(string id);
        Task<List<string>> GetAllBookmarkedVersesAsync(string userId);
        Task<List<BookmarkedVerses>> GetBookmarkedVerses(string userId);
    }
}