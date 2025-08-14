using Microsoft.AspNetCore.Mvc;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;
using Vegs.Service;

namespace Vegs.Controllers
{
    public class AdminController : Controller
    {
        private readonly IBlogService _blogService;
        private readonly ILikeService _likeService;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;
        public AdminController(ICustomerService customerService, IBlogService blogService
            ,ILikeService likeService, IProductService productService 
            , ICategoryService categoryService, IOrderService orderService)
        {
            _blogService = blogService;
            _categoryService = categoryService;
            _customerService = customerService;
            _likeService = likeService;
            _productService = productService;
            _orderService = orderService;
        }
        public IActionResult Index()
        {
            return View(Index);
        }

        [HttpPost]
        public IActionResult GetMinimumBlogs()
        {
            IEnumerable<BlogResponse> blogResponses = _blogService.GetMinimumBlogs();
            return View(blogResponses);
        }

        [HttpPost]
        public IActionResult GetAllBlogs()
        {
            IEnumerable<BlogResponse> Blogs = _blogService.GetAllBlogs();
            return View(Blogs);
        }


        [HttpGet]
        public IActionResult LikePost()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LikePost(Guid blogid, Guid customerid)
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
        public IActionResult BlogDetails(BlogRequestModel blogRequestModel)
        {
            BlogResponse blogResponse = _blogService.Details(blogRequestModel);
            return View(blogResponse);
        }


        [HttpGet]
        public IActionResult AddProduct()
        {
            var availableCategories = _categoryService.GetAllCategory();
            if (availableCategories == null || !availableCategories.Any())
            {

                availableCategories = new List<CategoryResponse>();
            }

            var model = new AddProductRequest
            {
                AvailableCategories = availableCategories
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult AddProduct(AddProductRequest addProductRequest , IFormFile formFile)
        {
            if(addProductRequest is null || formFile is null)
            {
                throw new ArgumentNullException();
            }
            ProductResponse productResponse = _productService.CreateProduct(addProductRequest, formFile);
            return RedirectToAction("GetAllProduct");
        }

        [HttpGet]
        public IActionResult GetAllProduct()
        {
            IEnumerable<ProductResponse> productResponses = _productService.GetAllProduct();
            return View(productResponses);
        }

        [HttpGet]
        public IActionResult UpdateProduct(Guid id)
        {
            var product = _productService.Product(id); 

            if (product == null)
            {
                return NotFound();
            }
            var availableCategories = _categoryService.GetAllCategory();
            
            var addProductRequest = new AddProductRequest
            {
                Id = product.id,
                ProductName = product.name,
                Type = product.type,
                Price = product.price,
                Quantity = product.Quantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.categoryid,
                AvailableCategories = availableCategories

            };

            return View(addProductRequest);
        }
        [HttpPost]
        public IActionResult UpdateProduct(AddProductRequest addProductRequest, IFormFile formFile)
        {
            if (addProductRequest is null || formFile is null)
            {
                throw new ArgumentNullException();
            }
            _productService.UpdateProduct(addProductRequest, formFile);
            return RedirectToAction("GetAllProduct");
        }


        [HttpGet]
        public IActionResult DeleteProduct(Guid id)
        {
            var product = _productService.Product(id);

            if (product == null)
            {
                return NotFound();
            }

            
            var productToDelete = new Product
            {
                Id = product.id,
                ProductName = product.name,
                Type = product.type,
                Price = product.price,
                Quantity = product.Quantity,
                ImageUrl = product.ImageUrl
            };

            return View(productToDelete); 
        }


        [HttpPost]
        public IActionResult DeleteProduct(Product product)
        {
            if (product == null)
            {
                
                return BadRequest("Invalid product data.");
            }           
            _productService.DeleteProduct(product);            
            return RedirectToAction("GetAllProduct");
        }




        [HttpPost]
        public IActionResult ProductDetails(AddProductRequest addProductRequest)
        {
            ProductResponse productResponse = _productService.ProductDetails(addProductRequest);
            return View(productResponse);
        }

        //public IActionResult GetProductsByCategories()
        //{

        //    var categories = _categoryService.GetAllCategory();


        //    var categoryProductViewModels = categories.Select(category => new CategoryProductViewModel
        //    {
        //        CategoryName = category.Name,
        //        Products = _productService.GetProductByCateGory(category.Name) 
        //    }).ToList();

        //    return View(categoryProductViewModels);
        //}
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentOrders(int count = 5)
        {
            var orders = await _orderService.GetRecentOrdersAsync(count);
            return Ok(orders);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            await _orderService.UpdateOrderAsync(order);
            return NoContent();
        }
        public IActionResult GetProductsByCategory(string categoryName)
        {
            
            var products = _productService.GetProductByCateGory(categoryName);

            
            ViewData["CategoryName"] = categoryName; 
            return View(products); 
        }

        public IActionResult GetProductByCategory(string categoryName)
        {

            var products = _productService.GetProductByCateGory(categoryName);


            ViewData["CategoryName"] = categoryName;
            return View(products);
        }

        [HttpGet]
        public IActionResult ProductCount()
        {
            int productCount = _productService.GetProductCount();
            ViewData["ProductCount"] = productCount;

            return View();
        }

        [HttpGet]
        public IActionResult GetDailyCustomerCount()
        {
            int customerCount = _orderService.GetDailyCustomerCount();
            return Json(new { count = customerCount });
        }

        [HttpGet]
        public IActionResult GetDailyOrderCount()
        {
            int orderCount = _orderService.GetDailyOrderCount();
            return Json(new { count = orderCount });
        }


        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(CategoryRequestModel categoryRequestModel)
        {
            if (categoryRequestModel is null)
            {
                throw new ArgumentNullException();
            }

            _categoryService.AddCategory(categoryRequestModel);
            return RedirectToAction("GetAllCategories");
        }

        [HttpPost]
        public IActionResult GetAllCategories()
        {
            IEnumerable<CategoryResponse> categoryResponses = _categoryService.GetAllCategory();
            return View(categoryResponses);
        }

        [HttpDelete]
        public IActionResult DeleteCategory(Category categoryRequestModel)
        {
            if (categoryRequestModel is null)
            {
                throw new ArgumentNullException();
            }
            _categoryService.RemoveCategory(categoryRequestModel);
            return RedirectToAction("GetAllCategories");
        }

        [HttpPut]
        public IActionResult EditCateGory(CategoryRequestModel categoryRequestModel)
        {
            if(categoryRequestModel is null)
            {
                throw new ArgumentNullException();
            }
            _categoryService.UpdateCategory(categoryRequestModel);
            return View("GetAllCategories");
        }


    }
}
