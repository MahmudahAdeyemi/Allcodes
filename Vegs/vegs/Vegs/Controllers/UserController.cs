using Microsoft.AspNetCore.Mvc;
using Vegs.CartSession;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;
using Vegs.Service;

namespace Vegs.Controllers
{
    public class UserController : Controller
    {
        private readonly IBlogService _blogService;
        private readonly ILikeService _likeService;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ICustomerService _customerService;
        private readonly ICommentService _commentService;
        private readonly IOrderService _orderservice;
        private readonly ICheckoutService _checkoutService;

        public UserController(ICustomerService customerService, IBlogService blogService
            , ILikeService likeService, IProductService productService
            , ICategoryService categoryService, ICommentService commentService
            ,IOrderService orderService, ICheckoutService checkoutService)
        {
            _blogService = blogService;
            _categoryService = categoryService;
            _customerService = customerService;
            _likeService = likeService;
            _productService = productService;
            _commentService = commentService;
            _orderservice = orderService;
            _checkoutService = checkoutService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateBlog()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBlog(BlogRequestModel addProductRequest, IFormFile formFile)
        {
            BlogResponse blog = _blogService.CreateBlog(addProductRequest, formFile);
            return RedirectToAction("GetAllBlogs");
        }

     
        public IActionResult GetAllBlogs()
        {
            IEnumerable<BlogResponse> Blogs = _blogService.GetAllBlogs();
            return View(Blogs);
        }

        [HttpPost]
        public IActionResult BlogDetails(BlogRequestModel blogRequestModel)
        {
            BlogResponse blogResponse = _blogService.Details(blogRequestModel);
            return View(blogResponse);
        }

        [HttpDelete]
        public IActionResult DeleteBlog(Blog blog)
        {
            if(blog is null)
            {
                throw new ArgumentNullException();
            }
            _blogService.DeleteBlog(blog);
            return RedirectToAction("GetAllBlogs");
        }

        [HttpGet]
        public IActionResult GetUserBlog(string fullname)
        {
            IEnumerable<BlogResponse> blogResponses = _blogService.GetUserBlog(fullname);
            return View(blogResponses);
        }

        [HttpPut]
        public IActionResult UpdateBlog(BlogRequestModel blogRequestModel , IFormFile formFile)
        {
          BlogResponse blogResponse =  _blogService.UpdateBlog(blogRequestModel, formFile);
            return RedirectToAction("GetAllBlogs");
        }

        [HttpPost]
       public IActionResult GetMinimumBlogs()
        {
            IEnumerable<BlogResponse> blogResponses = _blogService.GetMinimumBlogs();
            return View(blogResponses);
        }

        [HttpGet]
        public IActionResult LikePost()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LikePost(Guid blogid , Guid customerid)
        {
            _likeService.ToggleLike(blogid, customerid);
            return RedirectToAction("BlogDetails", new { id = blogid });
        }

        [HttpPost]
        public IActionResult GetLikeCount(int likeid)
        {
           int likeCount = _likeService.GetLikeCount(likeid);
            return View(likeCount);
        }

        [HttpGet]
        public IActionResult GetAllProduct()
        {
            IEnumerable<ProductResponse> productResponses = _productService.GetAllProduct();
            return View(productResponses);
        }

        [HttpPost]
        public IActionResult ProductDetails(AddProductRequest addProductRequest)
        {
            ProductResponse productResponse = _productService.ProductDetails(addProductRequest);
            return View(productResponse);
        }

        [HttpPost]
       public IActionResult GetProductByCategory(string categoryname)
        {
            IEnumerable<ProductResponse> productResponses = _productService.GetProductByCateGory(categoryname);
            return View(productResponses);
        }


        [HttpPut]
        public IActionResult UpdateProfile(CustomerRequestModel customerRequestModel)
        {
            if (customerRequestModel is null)
            {
                throw new ArgumentNullException();
            }

            _customerService.UpdateUser(customerRequestModel);
            return RedirectToAction("Details");
        }




        [HttpPost]
        public IActionResult AddToCart(Guid productId, int quantity)
        {
           
            var product = _productService.Product(productId);

            
            if (product == null)
            {
                return Json(new { success = false, message = "Product not found." });
            }

          
            var cart = CartSessionHelper.GetCart(HttpContext.Session);

            
            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem != null)
            {
                
                cartItem.Quantity += quantity;
            }
            else
            {
              
                cart.CartItems.Add(new CartItem
                {
                    ProductId = productId,   
                    ProductName = product.name,  
                    Quantity = quantity,     
                    Price = product.price    
                });
            }

           
            CartSessionHelper.SaveCart(HttpContext.Session, cart);

            
            return Json(new { success = true, message = "Product added to cart" });
        }



        public IActionResult CartIndex()
        {
           
            var cart = CartSessionHelper.GetCart(HttpContext.Session);

           
            if ((DateTime.UtcNow - cart.CreatedAt).TotalHours >= 24)
            {
                CartSessionHelper.ClearCart(HttpContext.Session);
                cart = new Cart { CreatedAt = DateTime.UtcNow };
            }

            return View(cart);
        }


        
        [HttpGet("GetCommentsByBlog/{blogId}")]
        public async Task<IActionResult> GetCommentsByBlog(Guid blogId)
        {
            var comments = await _commentService.GetCommentsByBlogIdAsync(blogId);
            return Ok(comments);
        }

        
        [HttpGet("GetCommentsByCustomer/{customerId}")]
        public async Task<IActionResult> GetCommentsByCustomer(Guid customerId)
        {
            
            var comments = await _commentService.GetCommentsByCustomerIdAsync(customerId);

            
            if (comments == null )
            {
                return NotFound(new { message = "No comments found for this customer." });
            }

            
            return Ok(comments);
        }

      
        [HttpPost("AddComment")]
        public async Task<IActionResult> AddComment([FromBody] Comment comment)
        {
            if (ModelState.IsValid)
            {
                await _commentService.AddCommentAsync(comment);
                return Ok(new { Message = "Comment added successfully!" });
            }

            return BadRequest(ModelState);
        }

        
        [HttpDelete("DeleteComment/{commentId}")]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            await _commentService.DeleteCommentAsync(commentId);
            return Ok(new { Message = "Comment deleted successfully!" });
        }

        [HttpGet("GetCommentCountByBlog/{blogId}")]
        public async Task<IActionResult> GetCommentCountByBlog(Guid blogId)
        {
            var count = await _commentService.GetCommentCountByBlogIdAsync(blogId);

            return Ok(new { BlogId = blogId, CommentCount = count });
        }

        [HttpGet]
        public async Task<IActionResult> Index(Guid customerId)
        {
            var checkout = await _checkoutService.GetCheckoutByCustomerIdAsync(customerId);

            if (checkout == null)
            {
                return View(new Checkout { CustomerId = customerId });
            }

            return View(checkout);
        }

       
        [HttpPost]
        public async Task<IActionResult> Submit(Guid customerId, Checkout checkout)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", checkout); 
            }

            checkout.CustomerId = customerId;
            await _checkoutService.CreateCheckoutAsync(customerId, checkout);

            return RedirectToAction("Confirmation", new { customerId });
        }

        
        public IActionResult Confirmation(Guid customerId)
        {
            return View();
        }
    }
}
