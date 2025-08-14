using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface ILikeRepository
    {
        Like AddLike(Guid userId, Guid postId);
        void RemoveLike(Guid userId, Guid postId);
        int GetLikeCount(int likeCount);
        bool IsLiked(Guid userId, Guid postId);
    }
}
