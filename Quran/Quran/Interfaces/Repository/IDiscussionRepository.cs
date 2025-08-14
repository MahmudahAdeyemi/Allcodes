using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IDiscussionRepository
    {
        Task AddMessageAsync(DiscussionMessage message);
        Task<List<DiscussionMessage>> GetAllMessagesAsync();
        Task<int> GetLikesCountAsync(int messageId);
        Task<DiscussionMessage> GetMessageByIdAsync(int id);
        Task<double> GetUserAverageRatingAsync(string targetUserId);
        Task<bool> HasUserLikedMessageAsync(int messageId, string userId);
        Task<bool> HasUserRatedAsync(string raterId, string targetUserId);
        Task SaveChangesAsync();
        Task RateUserAsync(UserRating rating);
    }
}