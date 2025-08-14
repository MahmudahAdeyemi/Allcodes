using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface ICheckoutRepository
    {
        Task<Checkout?> GetByCustomerIdAsync(Guid customerId);
        Task<Checkout> AddAsync(Checkout checkout);
    }

}
