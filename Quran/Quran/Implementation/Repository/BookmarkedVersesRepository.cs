using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class BookmarkedVersesRepository : IBookmarkedVersesRepository
    {
        private readonly MyContext _context;

        public BookmarkedVersesRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<BookmarkedVerses> GetByBookmarkedByVerseKeyAsync(string verseKey,string userId)
        {
            return await _context.BookmarkedVerses.FirstOrDefaultAsync(x => x.UserId == userId && x.VerseKey == verseKey);
        }
        public async Task<BookmarkedVerses> GetByIdAsync(string id)
        {
            return await _context.BookmarkedVerses.FindAsync(id);
        }
        public async Task<List<BookmarkedVerses>> GetBookmarkedVerses(string userId)
        {
            return await _context.BookmarkedVerses.Where(x => x.UserId == userId).ToListAsync();
        }
        public async Task AddBookmarkAsync(BookmarkedVerses bookmarked)
        {
            await _context.BookmarkedVerses.AddAsync(bookmarked);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteBookmarkAsync(string verseKey, string userId)
        {
            var bookmarked = await GetByBookmarkedByVerseKeyAsync(verseKey, userId);
            if (bookmarked != null)
            {
                _context.BookmarkedVerses.Remove(bookmarked);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<string>> GetAllBookmarkedVersesAsync(string userId)
        {
            return await _context.BookmarkedVerses
                .Where(bv => bv.UserId == userId)
                .Select(bv => bv.VerseKey)
                .ToListAsync();

        }

    }
}
