namespace Quran.Models.Entities
{
    public class ChatSession
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string ResponseId { get; set; }
        public List<ChatMessage> Messages { get; set; }
    }
}
