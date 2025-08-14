using System.Reflection.Metadata;

namespace Vegs.Models.Entities
{
    public class Customer
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string FullName => $"{FirstName} {LastName}";
        public string PhoneNumber { get; set; } = default!;
        public required string Email { get; set; }
        public required string Password { get; set; }

       
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public Guid Wallet { get; set; }
        public Wallet? Wallets { get; set; }

        public Guid? CheckoutId { get; set; } 
        public Checkout? Checkout { get; set; }
    }

}
