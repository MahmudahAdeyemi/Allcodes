namespace Vegs.Models.Entities
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ProductName { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; } = default!;
        public ICollection<ProductOrder> ProductOrders { get; set; } = [];
        public ICollection<Like> Likes { get; set; } = [];
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }


    }
}
