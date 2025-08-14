using Quran.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Quran.DTOs
{
    public class DiscussionDTO
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Likes { get; set; }
        public double AverageRating { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
    }
}
