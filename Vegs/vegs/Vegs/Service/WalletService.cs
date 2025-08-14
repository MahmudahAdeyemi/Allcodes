using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.Models.Entities;

namespace Vegs.Service
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;

        public WalletService(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

       
        public async Task<Wallet> GetOrCreateWalletAsync(Guid userId)
        {
            var wallet = await _walletRepository.GetWalletByUserIdAsync(userId);
            if (wallet == null)
            {
                wallet = await _walletRepository.CreateWalletAsync(userId);
            }
            return wallet;
        }

       
        public async Task AddFundsAsync(Guid walletId, decimal amount)
        {
            await _walletRepository.AddFundsAsync(walletId, amount);
        }

      
        public async Task DeductFundsAsync(Guid walletId, decimal amount)
        {
            await _walletRepository.DeductFundsAsync(walletId, amount);
        }

      
        public async Task<decimal> GetBalanceAsync(Guid walletId)
        {
            return await _walletRepository.GetBalanceAsync(walletId);
        }

   
        public async Task<Wallet> GetWalletDetailsAsync(Guid walletId)
        {
            return await _walletRepository.GetWalletDetailsAsync(walletId);
        }
    }

}
