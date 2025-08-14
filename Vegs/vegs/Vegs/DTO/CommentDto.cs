namespace Vegs.DTO
{
    public class CommentDto
    {
        public string  Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
