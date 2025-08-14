namespace Quran.Models.Entities
{
    public class MessageLike
    {
        public int Id { get; set; }

        public int MessageId { get; set; }
        public DiscussionMessage Message { get; set; }

        public string UserId { get; set; }
        public MyUser User { get; set; }

        public DateTime LikedAt { get; set; } = DateTime.Now;
    }
}
