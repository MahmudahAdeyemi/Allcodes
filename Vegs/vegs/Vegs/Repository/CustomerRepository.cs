using Microsoft.EntityFrameworkCore;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public CustomerRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public Customer AddUser(Customer customer)
        {
            _applicationDbContext.Customers.Add(customer);
            _applicationDbContext.SaveChanges();
            return customer;
        }

        public IEnumerable<Customer> Customers()
        {
            return _applicationDbContext.Customers.ToList();
        }

        public Customer GetUserById(Guid userId)
        {
            Customer customer = _applicationDbContext.Customers.FirstOrDefault(c => c.Id == userId);
            return customer;
        }

        public Customer UpdateUser(Customer customer)
        {
            Customer? customer1 = _applicationDbContext.Customers.FirstOrDefault(c => c.Id == customer.Id);
            _applicationDbContext.Customers.Update(customer1);
            _applicationDbContext.SaveChanges();
            return customer;
        }

        public int CountCustomersWithOrdersToday()
        {
            var today = DateTime.UtcNow.Date;
            return _applicationDbContext.Orders
                .Where(order => order.OrderDate.Date == today)
                .Select(order => order.CustomerId)
                .Distinct()
                .Count();
        }

    }
}
