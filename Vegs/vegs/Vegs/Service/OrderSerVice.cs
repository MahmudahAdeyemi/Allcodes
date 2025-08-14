using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.Models.Entities;

namespace Vegs.Service
{
    public class OrderSerVice : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
      
        public OrderSerVice( IOrderRepository orderRepository )
        {
            _orderRepository = orderRepository;
        }

        public int GetDailyCustomerCount()
        {
            return _orderRepository.CountCustomersWithOrdersToday();
        }

        public int GetDailyOrderCount()
        {
            return _orderRepository.CountOrdersToday();
        }
        public async Task<Order> GetOrderByIdAsync(Guid orderId)
        {
            return await _orderRepository.GetOrderByIdAsync(orderId);
        }

        public async Task<IEnumerable<Order>> GetRecentOrdersAsync(int count)
        {
            return await _orderRepository.GetRecentOrdersAsync(count);
        }

        public async Task CreateOrderAsync(Guid userWalletId, decimal totalPrice)
        {
            if (userWalletId == Guid.Empty)
            {
                throw new ArgumentException("User Wallet ID cannot be empty.", nameof(userWalletId));
            }

            if (totalPrice <= 0)
            {
                throw new ArgumentException("Total price must be greater than zero.", nameof(totalPrice));
            }

            
            var order = new Order
            {
                CustomerId = userWalletId,
                TotalAmount = totalPrice,
                
            };

            await _orderRepository.CreateOrderAsync(order);
        }


        public async Task UpdateOrderAsync(Order order)
        {
            await _orderRepository.UpdateOrderAsync(order);
        }

        public async Task DeleteOrderAsync(Guid orderId)
        {
            await _orderRepository.DeleteOrderAsync(orderId);
        }
    }
}
