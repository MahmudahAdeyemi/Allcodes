namespace Vegs.Models.Entities
{
    public class CartItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CartId { get; set; } 
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }

        public decimal Price { get; set; }
        public string ProductName { get; set; }

        public Cart Cart { get; set; }
        public Product Product { get; set; }
    }

}
