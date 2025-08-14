using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Contract.Service
{
    public interface IProductService
    {
        ProductResponse CreateProduct(AddProductRequest addProductRequest , IFormFile file);
        ProductResponse ProductDetails(AddProductRequest addProductRequest);
        IEnumerable<ProductResponse> GetAllProduct();
        void DeleteProduct(Product id);
        IEnumerable<ProductResponse> GetProductByCateGory(string name);
        ProductResponse UpdateProduct(AddProductRequest addProductRequest , IFormFile file);
        int GetProductCount();
        ProductResponse Product(Guid addProductRequest);
        IEnumerable<ProductResponse> Search(string query);
    }
}
