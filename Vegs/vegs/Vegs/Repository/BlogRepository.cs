using Microsoft.AspNetCore.Hosting.Builder;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class BlogRepository : IBlogRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public BlogRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public Blog AddBlog(Blog blog)
        {
            _applicationDbContext.Blogs.Add(blog);
            return blog;
        }      

        public void DeleteBlog(Blog blog)
        {
            Blog? blogs = _applicationDbContext.Blogs.FirstOrDefault(b => b.Id == blog.Id);
            _applicationDbContext.Remove(blogs);
        }

        public IEnumerable<Blog> GetAllBlogs()
        {
            return _applicationDbContext.Blogs.ToList();
        }

        public Blog GetBlogByID(Guid blogid)
        {
            Blog? blogs = _applicationDbContext.Blogs.FirstOrDefault(b => b.Id == blogid);
            return blogs;
        }

        public IEnumerable<Blog> GetBlogByUser(string fullname)
        {
            IEnumerable<Blog> blogs = _applicationDbContext.Blogs.Where(b =>
            b.Customer.FullName == fullname).ToList();
            return blogs;
        }

        public void SaveChanges()
        {
            _applicationDbContext.SaveChanges();
        }

        public Blog UpdateBlog(Blog blog)
        {
            Blog? blogs = _applicationDbContext.Blogs.FirstOrDefault(b => b.Id == blog.Id);
            _applicationDbContext.Blogs.Update(blogs);
            return blog;
        }

        public List<Blog> GetMinimumBlogs()
        {

            return _applicationDbContext.Blogs
                .OrderByDescending(b => b.DateCreated)
                .Take(5)
                .ToList();
        }
    }
}
