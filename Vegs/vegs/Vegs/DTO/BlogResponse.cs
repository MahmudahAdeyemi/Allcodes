namespace Vegs.DTO
{
    public class BlogResponse
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
        public string Fullname { get; set; }
        public DateTime DateCreated { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string HeaderTopics { get; set; }
        public List<CommentDto> Comments { get; set; }

       
        public BlogResponse(string imageUrl, string fullname, DateTime dateCreated, string productName, string description, string headerTopics)
        {
            ImageUrl = imageUrl;
            Fullname = fullname;
            DateCreated = dateCreated;
            ProductName = productName;
            Description = description;
            HeaderTopics = headerTopics;
        }
    }

}
