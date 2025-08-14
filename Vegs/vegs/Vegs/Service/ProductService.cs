using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;
using static System.Net.Mime.MediaTypeNames;

namespace Vegs.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICategoryRepository _categoryRepository;
        public ProductService(IProductRepository productRepository 
            ,IWebHostEnvironment webHostEnvironment, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _webHostEnvironment = webHostEnvironment;
            _categoryRepository = categoryRepository;

        }
        public ProductResponse CreateProduct(AddProductRequest addProductRequestModel, IFormFile file)
        {
            if (addProductRequestModel == null)
            {
                throw new ArgumentNullException(nameof(addProductRequestModel));
            }


            var category = _categoryRepository.GetCategoryById(addProductRequestModel.CategoryId);
            if (category == null)
            {
                throw new Exception("Invalid Category ID.");
            }


            if (file != null && file.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);


                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }


                addProductRequestModel.ImageUrl = "/images/" + fileName;
            }


            Product product = new Product
            {
                ProductName = addProductRequestModel.ProductName,
                ImageUrl = addProductRequestModel.ImageUrl,
                Price = addProductRequestModel.Price,
                Quantity = addProductRequestModel.Quantity,
                Type = addProductRequestModel.Type,
                Category = category
            };


            _productRepository.AddProduct(product);


            var productResponse = new ProductResponse(
                product.Id,
                product.ProductName,
                product.ImageUrl,
               product.Type,
               product.Price,
               product.Quantity,
               product.CategoryId
            );
            _productRepository.SaveChanges();
            return productResponse;
        }

        public void DeleteProduct(Product id)
        {
            _productRepository.Delete(id);
            _productRepository.SaveChanges();
        }

        public IEnumerable<ProductResponse> GetAllProduct()
        {
            var pro = _productRepository.GetAllProduct();
            if (pro is null)
            {
                throw new ArgumentNullException();
            }

            var Product = pro.Select(p => new ProductResponse(p.Id,p.ProductName
                , p.ImageUrl, p.Type, p.Price, p.Quantity,p.CategoryId)).ToList();
            return Product;
        }

        public IEnumerable<ProductResponse> Search(string query)
        {
            var pro = _productRepository.Search(query);
            if (pro is null)
            {
                throw new ArgumentNullException();
            }

            var Product = pro.Select(p => new ProductResponse(p.Id, p.ProductName
                , p.ImageUrl, p.Type, p.Price, p.Quantity,p.CategoryId)).ToList();
            return Product;
        }

        public IEnumerable<ProductResponse> GetProductByCateGory(string name)
        {
            var pro = _productRepository.GetByCategory(name);
            if(pro is null)
            {
                throw new ArgumentNullException();
            }

            var Product = pro.Select(p => new ProductResponse(p.Id,p.ProductName
                , p.ImageUrl, p.Type, p.Price, p.Quantity,p.CategoryId)).ToList();
            return Product;
        }

        public ProductResponse ProductDetails(AddProductRequest addProductRequest)
        {
            var pro = _productRepository.GetProductById(addProductRequest.CategoryId);
            if (pro is null)
            {
                throw new ArgumentNullException();
            }
            var product = new ProductResponse(pro.Id,pro.ProductName, pro.ImageUrl, pro.Type,pro.Price, pro.Quantity,pro.CategoryId);
            return product;
        }

        public ProductResponse Product (Guid addProductRequest)
        {
            var pro = _productRepository.GetProductById(addProductRequest);
            if (pro is null)
            {
                throw new ArgumentNullException();
            }
            var product = new ProductResponse(pro.Id,pro.ProductName, pro.ImageUrl, pro.Type, pro.Price, pro.Quantity,pro.CategoryId);
            return product;
        }

        

        public ProductResponse UpdateProduct(AddProductRequest addProductRequest , IFormFile file)
        {
            var category = _categoryRepository.GetCategoryById(addProductRequest.CategoryId);
            if (category == null)
            {
                throw new Exception("Invalid Category ID.");
            }
            if (file != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                addProductRequest.ImageUrl = "/images/" + fileName;
            }

            Product pro = new Product();
            pro.ProductName = addProductRequest.ProductName;
            pro.ImageUrl = addProductRequest.ImageUrl;
            pro.Price = addProductRequest.Price;
            pro.Quantity = addProductRequest.Quantity;
            pro.Type = addProductRequest.Type;
            pro.Category = category;

            _productRepository.UpdateProduct(pro);
            var productResponse = new ProductResponse(
                addProductRequest.Id,
              addProductRequest.ProductName,
               addProductRequest.ImageUrl,
              addProductRequest.Type,
              addProductRequest.Price,
              addProductRequest.Quantity,
              addProductRequest.CategoryId
           );
            _productRepository.SaveChanges();
            return productResponse;
        }

        public int GetProductCount()
        {
            return _productRepository.GetProductCount();
        }
    }
}
