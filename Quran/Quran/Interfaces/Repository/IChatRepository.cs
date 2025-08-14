using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IChatRepository
    {
        Task AddSessionAsync(ChatSession session);
        Task<ChatSession> GetSessionByUserIdAsync(string userId);
        Task AddMessageAsync(ChatMessage message);
        Task<List<ChatMessage>> GetMessagesByUserIdAsync(string userId);
        Task UpdateResponseIdAsync(int sessionId, string newResponseId);
    }
}