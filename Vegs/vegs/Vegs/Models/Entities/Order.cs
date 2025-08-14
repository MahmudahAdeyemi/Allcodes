using Vegs.Models.Enum;

namespace Vegs.Models.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 

       
        public ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();

        public Guid CustomerId { get; set; }  

        public Customer Customer { get; set; } 

        public DateTime OrderDate { get; set; } 

        public OrderStatus Status { get; set; } = OrderStatus.pending;
        public decimal TotalAmount { get; set; }
    }


}
