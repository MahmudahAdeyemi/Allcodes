using System.Linq.Expressions;
using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface IProductRepository
    {

        Product AddProduct(Product product);
        Product GetProductById(Guid id);
        IEnumerable<Product> GetAllProduct();
        void Delete(Product product);
        IEnumerable<Product> GetByCategory(string categoryName);
        Product UpdateProduct(Product product);
        Product GetBy(Expression<Func<Product, bool>> expression);
        int GetProductCount();
        bool Check(string name);
        void SaveChanges();
        IEnumerable<Product> Search(string query);
    }
}
