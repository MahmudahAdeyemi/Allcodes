using System.ComponentModel.DataAnnotations;
using Vegs.DTO;
using Vegs.Models.Entities;

namespace Vegs.Models.RequestModel
{
    public class AddProductRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string ProductName { get; set; } = default!;
        [Required]
        public string ImageUrl { get; set; } = default!;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public string Type { get; set; } = default!;
        [Required]
        public List<CategoryResponse> AvailableCategories { get; set; }
        public Guid CategoryId { get; set; }

    }
}
