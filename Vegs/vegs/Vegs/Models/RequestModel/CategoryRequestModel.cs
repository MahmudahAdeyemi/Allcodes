using System.ComponentModel.DataAnnotations;

namespace Vegs.Models.RequestModel
{
    public class CategoryRequestModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; } = default!;
    }
}
