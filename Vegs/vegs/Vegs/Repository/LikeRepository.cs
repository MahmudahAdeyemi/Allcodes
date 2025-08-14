using Microsoft.EntityFrameworkCore;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class LikeRepository : ILikeRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public LikeRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public Like AddLike(Guid userId, Guid postId)
        {
            var like = new Like
            {
                CustomerId = userId,
                BlogId = postId,
            };
            _applicationDbContext.Likes.Add(like);
            _applicationDbContext.SaveChanges();
            return like;
        }
        public bool IsLiked(Guid userId, Guid postId)
        {
            return _applicationDbContext.Likes.Any(l => l.CustomerId == userId && l.BlogId == postId);
        }

        public int GetLikeCount(int likeCount)
        {
            return _applicationDbContext.Likes.Count(l => l.LikeID == likeCount);
        }

       

        public void RemoveLike(Guid userId, Guid postId)
        {

            Like? likes = _applicationDbContext.Likes.FirstOrDefault(l => l.CustomerId == userId && l.BlogId == postId);
            if (likes != null)
            {
                _applicationDbContext.Likes.Remove(likes);
                _applicationDbContext.SaveChanges();
            }           

        }
    }
}
