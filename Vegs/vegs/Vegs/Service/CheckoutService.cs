using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.Models.Entities;

namespace Vegs.Service
{
    public class CheckoutService : ICheckoutService
    {
        private readonly ICheckoutRepository _checkoutRepository;

        public CheckoutService(ICheckoutRepository checkoutRepository)
        {
            _checkoutRepository = checkoutRepository;
        }

        public async Task<Checkout> CreateCheckoutAsync(Guid customerId, Checkout checkoutDetails)
        {
            checkoutDetails.CustomerId = customerId;
            return await _checkoutRepository.AddAsync(checkoutDetails);
        }

        public async Task<Checkout?> GetCheckoutByCustomerIdAsync(Guid customerId)
        {
            return await _checkoutRepository.GetByCustomerIdAsync(customerId);
        }
    }

}
