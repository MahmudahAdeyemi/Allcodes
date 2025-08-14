using Microsoft.AspNetCore.Hosting;
using System.Reflection.Metadata;
using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;
using Vegs.Repository;
using static System.Reflection.Metadata.BlobBuilder;

namespace Vegs.Service
{
    public class BlogService : IBlogService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IBlogRepository _blogRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public BlogService(IBlogRepository blogRepository, IWebHostEnvironment webHostEnvironment
            ,ICustomerRepository customerRepository)
        {
            _blogRepository = blogRepository;
            _webHostEnvironment = webHostEnvironment;
            _customerRepository = customerRepository;
        }
        public BlogResponse CreateBlog(BlogRequestModel blogRequestModel, IFormFile formFile)
        {
            if (blogRequestModel == null)
            {
                throw new ArgumentNullException(nameof(blogRequestModel));
            }

            
            var customer = _customerRepository.GetUserById(blogRequestModel.Userid);
            if (customer == null)
            {
                throw new ArgumentException("Invalid CustomerId. Customer does not exist.");
            }

          
            if (formFile != null && formFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(formFile.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    throw new ArgumentException("Invalid file type. Only image files are allowed.");
                }

                string fileName = Guid.NewGuid() + extension;
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    formFile.CopyTo(stream);
                }

                blogRequestModel.Image = "/images/" + fileName;
            }

           
            Blog product = new Blog
            {
                HeaderTopic = blogRequestModel.HeaderTopic,
                Image = blogRequestModel.Image,
                Description = blogRequestModel.Description,
                NameOfProduct = blogRequestModel.NameOfProduct,
                CustomerId = blogRequestModel.Id,
                DateCreated = DateTime.UtcNow,
            };

            
            try
            {
                _blogRepository.AddBlog(product);
                _blogRepository.SaveChanges();
            }
            catch (Exception ex)
            {
               
                throw new Exception("An error occurred while creating the blog. Please try again.");
            }

           
            var blogResponse = new BlogResponse(
                product.Image,
                customer.FullName,
                product.DateCreated,
                product.HeaderTopic,
                product.NameOfProduct,
                product.Description
            );

            return blogResponse;
        }



        public void DeleteBlog(Blog blogid)
        {
            _blogRepository.DeleteBlog(blogid);
        }

        public BlogResponse Details(BlogRequestModel blogRequestModel)
        {
            var blog = _blogRepository.GetBlogByID(blogRequestModel.Id);
            if (blog is null)
            {
                throw new ArgumentNullException();
            }
            var _blog = new BlogResponse(blog.Image, blog.Customer.FullName
                , blog.DateCreated, blog.NameOfProduct, blog.Description, blog.HeaderTopic);
            return _blog;
        }

        public IEnumerable<BlogResponse> GetAllBlogs()
        {
            var blogs = _blogRepository.GetAllBlogs();
            if(blogs is null)
            {
                throw new ArgumentNullException();
            }
            var _blogs = blogs.Select(b => new BlogResponse(b.Image
                , b.Customer.FullName, b.DateCreated, b.NameOfProduct
                , b.Description, b.HeaderTopic)).ToList();

            return _blogs;
        }

        public IEnumerable<BlogResponse> GetMinimumBlogs()
        {
            var blog = _blogRepository.GetMinimumBlogs();
            if (blog is null)
            {
                throw new ArgumentNullException();
            }
            var blogs = blog.Select(b => new BlogResponse(b.Image
                , b.Customer.FullName, b.DateCreated, b.NameOfProduct
                , b.Description, b.HeaderTopic)).ToList();

            return blogs;        
        }

        public IEnumerable<BlogResponse> GetUserBlog(string fullname)
        {
            var blog = _blogRepository.GetBlogByUser(fullname);
            if(blog is null)
            {
                throw new ArgumentNullException();
            }
            var _blogs = blog.Select(b => new BlogResponse(b.Image
                 , b.Customer.FullName, b.DateCreated, b.NameOfProduct
                 , b.Description, b.HeaderTopic)).ToList();

            return _blogs;
        }

        public BlogResponse UpdateBlog(BlogRequestModel blogRequestModel, IFormFile formFile)
        {
            var blog = _blogRepository.GetBlogByID(blogRequestModel.Id);
            if (blog == null)
            {
                throw new Exception("Invalid blog ID.");
            }
            if (formFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(formFile.FileName);
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    formFile.CopyTo(stream);
                }

                blogRequestModel.Image = "/images/" + fileName;
            }

            Blog pro = new Blog();
            pro.Image = blogRequestModel.Image;
            pro.DateCreated = DateTime.UtcNow;
            pro.HeaderTopic = blogRequestModel.HeaderTopic;
            pro.Description = blogRequestModel.Description;
            pro.NameOfProduct = blogRequestModel.NameOfProduct;
         

            _blogRepository.UpdateBlog(pro);
            var blogResponse = new BlogResponse(
               pro.Image,
               pro.Customer.FullName,
               pro.DateCreated,
              pro.HeaderTopic,
              pro.NameOfProduct,
              pro.Description
           );
            _blogRepository.SaveChanges();
            return blogResponse;
        }
    }
}
