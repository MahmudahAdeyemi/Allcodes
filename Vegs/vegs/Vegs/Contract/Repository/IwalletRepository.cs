using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface IWalletRepository
    {
        Task<Wallet> GetWalletByUserIdAsync(Guid userId); 
        Task<Wallet> CreateWalletAsync(Guid userId);
        Task AddFundsAsync(Guid walletId, decimal amount); 
        Task DeductFundsAsync(Guid walletId, decimal amount);
        Task<decimal> GetBalanceAsync(Guid walletId);
        Task<Wallet> GetWalletDetailsAsync(Guid walletId); 
    }

}
