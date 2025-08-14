namespace Vegs.Models.Entities
{
    public class ProductOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 
        public Guid ProductId { get; set; } 
        public Product Product { get; set; }  
        public Guid OrderId { get; set; } 
        public Order Order { get; set; }  
        public int Quantity { get; set; } 
        public decimal Price { get; set; }  
        public decimal TotalPrice => Price * Quantity; 
    }

}
