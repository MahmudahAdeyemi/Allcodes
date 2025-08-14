using Microsoft.EntityFrameworkCore;
using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class WalletRepository : IWalletRepository
    {
        private readonly ApplicationDbContext _context;

        public WalletRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<Wallet> GetWalletByUserIdAsync(Guid userId)
        {
            return await _context.wallets.FirstOrDefaultAsync(w => w.CustomerId == userId);
        }


        public async Task<Wallet> CreateWalletAsync(Guid userId)
        {
          
            var customerExists = await _context.Customers.AnyAsync(c => c.Id == userId);
            if (!customerExists)
            {
                throw new Exception("Customer does not exist.");
            }

            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                CustomerId = userId,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _context.wallets.AddAsync(wallet);
            await _context.SaveChangesAsync();

            return wallet;
        }



        public async Task AddFundsAsync(Guid walletId, decimal amount)
        {
            var wallet = await _context.wallets.FindAsync(walletId);
            if (wallet == null) throw new InvalidOperationException("Wallet not found.");

            
            wallet.Balance += amount;
            wallet.UpdatedAt = DateTime.Now;

            
            var transaction = new Transaction
            {
                WalletId = wallet.Id,
                Amount = amount,
                TransactionType = "Deposit",
                TransactionDate = DateTime.Now
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }



        public async Task DeductFundsAsync(Guid walletId, decimal amount)
        {
            var wallet = await _context.wallets.FindAsync(walletId);
            if (wallet == null) throw new InvalidOperationException("Wallet not found.");

            if (wallet.Balance < amount)
                throw new InvalidOperationException("Insufficient funds.");

            
            wallet.Balance -= amount;
            wallet.UpdatedAt = DateTime.Now;

            
            var transaction = new Transaction
            {
                WalletId = wallet.Id,
                Amount = amount,
                TransactionType = "Withdrawal",
                TransactionDate = DateTime.Now
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }



        public async Task<decimal> GetBalanceAsync(Guid walletId)
        {
            var wallet = await _context.wallets.FindAsync(walletId);
            if (wallet == null)
            {
                throw new InvalidOperationException("Wallet not found.");
            }
            return wallet.Balance;
        }

        
        public async Task<Wallet> GetWalletDetailsAsync(Guid walletId)
        {
            var wallet = await _context.wallets
                .FirstOrDefaultAsync(w => w.Id == walletId);

            if (wallet == null)
            {
                throw new InvalidOperationException("Wallet not found.");
            }
            return wallet;
        }
    }

}
