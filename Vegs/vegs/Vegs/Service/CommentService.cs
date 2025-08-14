using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.Models.Entities;

namespace Vegs.Service
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<int> GetCommentCountByBlogIdAsync(Guid blogId)
        {
            return await _commentRepository.GetCommentCountByBlogIdAsync(blogId);
        }

        public async Task<IEnumerable<Comment>> GetCommentsByBlogIdAsync(Guid blogId)
        {
            return await _commentRepository.GetCommentsByBlogIdAsync(blogId);
        }

        public async Task<IEnumerable<Comment>> GetCommentsByCustomerIdAsync(Guid customerId)
        {
            return await _commentRepository.GetCommentsByCustomerIdAsync(customerId);
        }

        public async Task AddCommentAsync(Comment comment)
        {
            await _commentRepository.AddCommentAsync(comment);
        }

        public async Task DeleteCommentAsync(Guid commentId)
        {
            await _commentRepository.DeleteCommentAsync(commentId);
        }
    }

}
