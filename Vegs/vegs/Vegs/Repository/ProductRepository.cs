using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public ProductRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public Product AddProduct(Product product)
        {
            _applicationDbContext.Products.Add(product);
            return product;
        }

        public bool Check(string name)
        {
            bool check = _applicationDbContext.Products.Any(c => c.ProductName == name);
            return check;
        }

        public void Delete(Product product)
        {
            Product? product1 = _applicationDbContext.Products
                .FirstOrDefault(p => p.Id == product.Id);
            _applicationDbContext.Products.Remove(product1);

        }
        public IEnumerable<Product> Search(string query)
        {
            IEnumerable<Product> pro = _applicationDbContext.Products.Where(p => p.Category.Name == query
            || p.ProductName == query).ToList();
            return pro;
        }


        public IEnumerable<Product> GetAllProduct()
        {
            return _applicationDbContext.Products.ToList();
        }

        public Product GetBy(Expression<Func<Product, bool>> expression)
        {
            Product? product = _applicationDbContext.Products.FirstOrDefault(expression);
            return product;
        }

        public IEnumerable<Product> GetByCategory(string categoryName)
        {
            IEnumerable<Product> products = _applicationDbContext.Products
                .Where(p => p.Category.Name == categoryName)             
                .ToList();
            return products;
        }

        public Product GetProductById(Guid id)
        {
            Product? product = _applicationDbContext.Products.FirstOrDefault(p => p.Id == id);
            return product;
        }

        public void SaveChanges()
        {
            _applicationDbContext.SaveChanges();
        }

        public Product UpdateProduct(Product product)
        {
          Product? product1 =  _applicationDbContext.Products.FirstOrDefault(p => p.Id == product.Id);
            _applicationDbContext.Products.Update(product1);
            return product1;
        }

        public int GetProductCount()
        {
            return _applicationDbContext.Products.Count();
        }
    }
}
