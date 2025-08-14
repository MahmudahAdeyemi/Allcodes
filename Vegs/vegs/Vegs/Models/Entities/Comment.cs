namespace Vegs.Models.Entities
{
    public class Comment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BlogId { get; set; } 
        public Guid CustomerId { get; set; } 
        
        public Customer? Customer { get; set; }

        public string CommentText { get; set; } = default!;
        public DateTime CreatedAt { get; set; }  
    }


}
