using System.Linq.Expressions;
using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface IBlogRepository
    {
        Blog AddBlog(Blog blog);
        Blog UpdateBlog(Blog blog);
        void DeleteBlog(Blog blog);
        IEnumerable<Blog> GetAllBlogs();
        Blog GetBlogByID(Guid blogid);
        IEnumerable<Blog> GetBlogByUser(string fullname);
        void SaveChanges();

        List<Blog> GetMinimumBlogs();
    }
}
