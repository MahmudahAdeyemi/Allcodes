namespace Quran.DTOs
{
    public class ChatDTO
    {
        public string Role { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
