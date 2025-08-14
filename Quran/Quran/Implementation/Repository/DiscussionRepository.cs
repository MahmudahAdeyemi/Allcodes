using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class DiscussionRepository : IDiscussionRepository
    {
        private readonly MyContext _context;

        public DiscussionRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<List<DiscussionMessage>> GetAllMessagesAsync()
        {
            return await _context.DiscussionMessages
                .Include(m => m.User)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }
        public async Task<DiscussionMessage> GetMessageByIdAsync(int id)
        {
            return await _context.DiscussionMessages
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
        public async Task AddMessageAsync(DiscussionMessage message)
        {
            _context.DiscussionMessages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }



        public async Task<bool> HasUserLikedMessageAsync(int messageId, string userId)
        {
            var message = await _context.DiscussionMessages.FindAsync(messageId);
            return message?.MessageLikes.Any(x => x.UserId == userId) ?? false;
        }
        public async Task<int> GetLikesCountAsync(int messageId)
        {
            var message = await _context.DiscussionMessages.FindAsync(messageId);
            return message?.Likes ?? 0;
        }
        public async Task RateUserAsync(UserRating rating)
        {
            _context.UserRatings.Add(rating);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> HasUserRatedAsync(string raterId, string targetUserId)
        {
            return await _context.UserRatings.AnyAsync(r =>
                r.RatedUserId == raterId && r.RatedByUserId == targetUserId);
        }
        public async Task<double> GetUserAverageRatingAsync(string targetUserId)
        {
            var ratings = await _context.UserRatings
                .Where(r => r.RatedUserId == targetUserId)
                .ToListAsync();

            if (ratings.Count == 0)
                return 0;

            return ratings.Average(r => r.Score);
        }


    }
}
