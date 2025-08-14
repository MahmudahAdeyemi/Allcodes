using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface ICustomerRepository
    {
        Customer AddUser(Customer customer);
        Customer UpdateUser(Customer customer);
        Customer GetUserById(Guid userId);    
        IEnumerable<Customer> Customers();
        int CountCustomersWithOrdersToday();
    }
}
