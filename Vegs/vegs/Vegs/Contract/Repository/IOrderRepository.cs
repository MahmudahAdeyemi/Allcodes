using Microsoft.EntityFrameworkCore;
using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface IOrderRepository
    {
        int CountCustomersWithOrdersToday();
        int CountOrdersToday();
        Task<Order> GetOrderByIdAsync(Guid orderId);
        Task<IEnumerable<Order>> GetRecentOrdersAsync(int count);
        Task CreateOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(Guid orderId);

    }
}
