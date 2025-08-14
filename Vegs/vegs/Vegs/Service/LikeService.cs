using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.Repository;

namespace Vegs.Service
{   
    public class LikeService : ILikeService
    {
        private readonly ILikeRepository _likeRepository;

        public LikeService(ILikeRepository likeRepository)
        {
            _likeRepository = likeRepository;
        }

       
        public void ToggleLike(Guid userId, Guid postId)
        {
            if (_likeRepository.IsLiked(userId, postId))
            {
                
                _likeRepository.RemoveLike(userId, postId);
            }
            else
            {
               
                _likeRepository.AddLike(userId, postId);
            }
        }

       
        public int GetLikeCount(int postId)
        {
            return _likeRepository.GetLikeCount(postId);
        }
    }

}
