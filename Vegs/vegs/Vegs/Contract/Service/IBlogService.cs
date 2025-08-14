using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Contract.Service
{
    public interface IBlogService
    {
        BlogResponse CreateBlog(BlogRequestModel blogRequestModel , IFormFile formFile);
        BlogResponse UpdateBlog(BlogRequestModel blogRequestModel, IFormFile formFile);
        void DeleteBlog(Blog blogid);
        IEnumerable<BlogResponse> GetAllBlogs();
        BlogResponse Details(BlogRequestModel blogRequestModel);
        IEnumerable<BlogResponse> GetUserBlog(string fullname);
        IEnumerable<BlogResponse> GetMinimumBlogs();
        
        
    }
}
