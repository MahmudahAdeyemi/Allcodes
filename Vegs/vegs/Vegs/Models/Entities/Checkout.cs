namespace Vegs.Models.Entities
{
    
        public class Checkout
        {
            public Guid Id { get; set; } = Guid.NewGuid();

           
            public string Address { get; set; } = default!;
            public string City { get; set; } = default!;
            public string State { get; set; } = default!;
            public string PostalCode { get; set; } = default!;
            public string Country { get; set; } = default!;

           
            public Guid CustomerId { get; set; }


            public Customer Customer { get; set; } = default!;
        }

    
}
