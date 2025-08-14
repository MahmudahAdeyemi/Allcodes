using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetCommentsByBlogIdAsync(Guid blogId); 
        Task<IEnumerable<Comment>> GetCommentsByCustomerIdAsync(Guid customerId); 
        Task AddCommentAsync(Comment comment); 
        Task UpdateCommentAsync(Comment comment);
        Task DeleteCommentAsync(Guid commentId);
        Task<int> GetCommentCountByBlogIdAsync(Guid blogId);
    }

}
