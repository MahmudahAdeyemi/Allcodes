namespace Vegs.Models.Entities
{
    public class Like
    {       
        public int LikeID { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
        public Guid BlogId { get; set; }
        public Blog? blogs { get; set; }
        public Customer Customer { get; set; }
        public Guid CustomerId { get; set; }
    }
}
