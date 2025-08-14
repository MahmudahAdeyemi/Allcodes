namespace Vegs.Models.Entities
{
    public class Cart
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int UserId { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        public decimal Subtotal => CartItems.Sum(item => item.Quantity * item.Price);

        public decimal Total => Subtotal;
    }

}
