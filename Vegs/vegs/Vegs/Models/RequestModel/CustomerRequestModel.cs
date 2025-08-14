using System.ComponentModel.DataAnnotations;

namespace Vegs.Models.RequestModel
{
    public class CustomerRequestModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string FirstName { get; set; } = default!;
        [Required]
        public string LastName { get; set; } = default!;
        [Required]
        public string PhoneNumber { get; set; } = default!;
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string Password { get; set; }
    }
}
