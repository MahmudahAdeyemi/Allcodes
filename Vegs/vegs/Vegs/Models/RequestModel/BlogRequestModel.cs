using System.ComponentModel.DataAnnotations;
using Vegs.Models.Entities;

namespace Vegs.Models.RequestModel
{
    public class BlogRequestModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string NameOfProduct { get; set; } = default!;
        [Required]
        public string Image { get; set; } = default!;
        [Required]
        public string HeaderTopic { get; set; } = default!;
        [Required]
        public string Description { get; set; } = default!;
        public Guid Userid { get; set; }
    }
}
