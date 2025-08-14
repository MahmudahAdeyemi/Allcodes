namespace Vegs.Models.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }  
        public Guid WalletId { get; set; } 
        public Wallet Wallet { get; set; } 

        public decimal Amount { get; set; } 
        public string TransactionType { get; set; } 
        public DateTime TransactionDate { get; set; }  
    }


}
