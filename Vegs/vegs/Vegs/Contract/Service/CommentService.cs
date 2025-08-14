using Vegs.Models.Entities;

namespace Vegs.Contract.Service
{
    public interface ICommentService
    {
        Task<IEnumerable<Comment>> GetCommentsByCustomerIdAsync(Guid blogId);
        Task<IEnumerable<Comment>> GetCommentsByBlogIdAsync(Guid blogId);
        Task AddCommentAsync(Comment comment);
        Task DeleteCommentAsync(Guid commentId);
        Task<int> GetCommentCountByBlogIdAsync(Guid blogId);
    }

}
