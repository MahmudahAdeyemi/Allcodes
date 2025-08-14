namespace Quran.Models.Entities
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int ChatSessionId { get; set; }
        public ChatSession Session { get; set; }

        public string Role { get; set; } 
        public string Content { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
