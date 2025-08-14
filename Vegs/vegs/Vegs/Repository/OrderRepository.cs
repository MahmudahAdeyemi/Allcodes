using Microsoft.AspNetCore.Hosting.Builder;
using Microsoft.EntityFrameworkCore;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public OrderRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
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

        public int CountOrdersToday()
        {
            var today = DateTime.UtcNow.Date;
            return _applicationDbContext.Orders
                .Where(order => order.OrderDate.Date == today)
                .Count();
        }

        public async Task<Order> GetOrderByIdAsync(Guid orderId)
        {
            return await _applicationDbContext.Orders
                .Include(o => o.ProductOrders)
                .ThenInclude(po => po.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<IEnumerable<Order>> GetRecentOrdersAsync(int count)
        {
            return await _applicationDbContext.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task CreateOrderAsync(Order order)
        {
            await _applicationDbContext.Orders.AddAsync(order);
            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _applicationDbContext.Orders.Update(order);
            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(Guid orderId)
        {
            var order = await _applicationDbContext.Orders.FindAsync(orderId);
            if (order != null)
            {
                _applicationDbContext.Orders.Remove(order);
                await _applicationDbContext.SaveChangesAsync();
            }
        }

    }
}
