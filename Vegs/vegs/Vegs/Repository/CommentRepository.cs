using Microsoft.EntityFrameworkCore;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comment>> GetCommentsByBlogIdAsync(Guid blogId)
        {
            return await _context.Comments
                                 .Where(c => c.BlogId == blogId)
                                 .Include(c => c.Customer) 
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Comment>> GetCommentsByCustomerIdAsync(Guid customerId)
        {
            return await _context.Comments
                                 .Where(c => c.CustomerId == customerId)
                                 .Include(c => c.Customer)  
                                 .ToListAsync();
        }

        public async Task AddCommentAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCommentAsync(Comment comment)
        {
            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCommentAsync(Guid commentId)
        {
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetCommentCountByBlogIdAsync(Guid blogId)
        {
            return await _context.Comments.CountAsync(c => c.BlogId == blogId);
        }

    }

}
