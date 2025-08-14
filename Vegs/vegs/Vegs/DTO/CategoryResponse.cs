namespace Vegs.DTO
{
    public class CategoryResponse
    {
        public Guid Id { get; set; } 
        public string Name;

        public CategoryResponse(string name, Guid id)
        {
            Id = id;
            Name = name;
        }
        public CategoryResponse(string name)
        {
            Name = name;
        }

    }
}
