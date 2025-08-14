using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class ChatRepository : IChatRepository
    {
        private readonly MyContext _context;

        public ChatRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<ChatSession> GetSessionByUserIdAsync(string userId)
        {

            return await _context.ChatSessions
                .Where(x => x.UserId == userId)
                .Include(x => x.Messages)
                .FirstOrDefaultAsync();
        }
        public async Task AddMessageAsync(ChatMessage message)
        {
            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();
        }
        public async Task<List<ChatMessage>> GetMessagesByUserIdAsync(string userId)
        {
            return await _context.ChatMessages
                .Where(m => m.Session.UserId == userId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }
        public async Task UpdateResponseIdAsync(int sessionId, string newResponseId)
        {
            var session = await _context.ChatSessions.FindAsync(sessionId);
            if (session != null)
            {
                session.ResponseId = newResponseId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddSessionAsync(ChatSession session)
        {
            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync();
        }

    }
}
