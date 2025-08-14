using System.ComponentModel.DataAnnotations;

namespace Quran.Models.Entities
{
    public class DiscussionMessage
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public MyUser User { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int Likes { get; set; } = 0;

        public ICollection<UserRating> Ratings { get; set; } = [];

        public ICollection<MessageLike> MessageLikes { get; set; } = new List<MessageLike>();
    }

}
