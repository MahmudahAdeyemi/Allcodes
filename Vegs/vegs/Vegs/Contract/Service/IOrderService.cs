using Vegs.Models.Entities;

namespace Vegs.Contract.Service
{
    public interface IOrderService
    {
        int GetDailyCustomerCount();
        int GetDailyOrderCount();
        Task<Order> GetOrderByIdAsync(Guid orderId);
        Task<IEnumerable<Order>> GetRecentOrdersAsync(int count);
        Task CreateOrderAsync(Guid userWalletId, decimal totalPrice);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(Guid orderId);

    }
}
