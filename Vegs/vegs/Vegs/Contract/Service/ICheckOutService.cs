using Vegs.Models.Entities;

namespace Vegs.Contract.Service
{
    public interface ICheckoutService
    {
        Task<Checkout> CreateCheckoutAsync(Guid customerId, Checkout checkoutDetails);
        Task<Checkout?> GetCheckoutByCustomerIdAsync(Guid customerId);
    }

}
