using System.ComponentModel.DataAnnotations;

namespace Quran.Models.Entities
{
    public class UserRating
    {
        public int Id { get; set; }

        public int MessageId { get; set; }
        public DiscussionMessage Message { get; set; }

        public string RatedByUserId { get; set; }
        public MyUser RatedByUser { get; set; }
        public string RatedUserId { get; set; }
        public MyUser RatedUser { get; set; }

        [Range(1, 5)]
        public int Score { get; set; }

        public DateTime RatedOn { get; set; } = DateTime.Now;
    }
}
