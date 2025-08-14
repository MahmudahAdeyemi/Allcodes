using Vegs.Models.Entities;

namespace Vegs.Contract.Service
{
    public interface IWalletService
    {
        Task<Wallet> GetOrCreateWalletAsync(Guid userId); 
        Task AddFundsAsync(Guid walletId, decimal amount); 
        Task DeductFundsAsync(Guid walletId, decimal amount);
        Task<decimal> GetBalanceAsync(Guid walletId);
        Task<Wallet> GetWalletDetailsAsync(Guid walletId);
    }

}
