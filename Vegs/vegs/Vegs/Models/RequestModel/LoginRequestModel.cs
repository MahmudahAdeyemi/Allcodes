using System.ComponentModel.DataAnnotations;

namespace Vegs.Models.RequestModel
{
    public class LoginRequestModel
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        public required string Password { get; set; }
    }
}
