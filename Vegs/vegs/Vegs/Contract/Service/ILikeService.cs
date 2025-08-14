namespace Vegs.Contract.Service
{
    public interface ILikeService
    {
        void ToggleLike(Guid userId, Guid postId);
        int GetLikeCount(int postId);
    }
}
