using Microsoft.EntityFrameworkCore;
using Vegs.Models.Entities;

namespace Vegs.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Checkout)
                .WithOne(c => c.Customer)
                .HasForeignKey<Checkout>(c => c.CustomerId); 
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Checkout> checkouts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Wallet> wallets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }

}
