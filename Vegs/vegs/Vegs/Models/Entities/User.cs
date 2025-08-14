namespace Vegs.Models.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Email { get; set; }
        public required string Password { get; set; }

        public ICollection<Customer> Customers { get; set; } = [];

      
    }
    public class Admin
    {
        public  string Email { get; set; }
        public  string Password { get; set; }
    }
}
