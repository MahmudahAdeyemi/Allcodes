namespace Vegs.Models.Entities
{
    public class Blog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NameOfProduct { get; set; } = default!;
        public string Image { get; set; } = default!;
        public string HeaderTopic { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public ICollection<Like> Likes { get; set; } = [];

    }
}
