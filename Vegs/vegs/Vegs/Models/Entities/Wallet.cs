namespace Vegs.Models.Entities
{
    public class Wallet
    {
        public Guid Id { get; set; } 
        public decimal Balance { get; set; }
        public string Currency { get; set; } = "NGN"; 
        public Guid CustomerId { get; set; } 
        public Customer? Customer { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; } 
    }


}
