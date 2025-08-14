using Microsoft.EntityFrameworkCore;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class CheckoutRepository : ICheckoutRepository
    {
        private readonly ApplicationDbContext _context;

        public CheckoutRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Checkout?> GetByCustomerIdAsync(Guid customerId)
        {
            return await _context.checkouts.FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task<Checkout> AddAsync(Checkout checkout)
        {
            _context.checkouts.Add(checkout);
            await _context.SaveChangesAsync();
            return checkout;
        }
    }

}
