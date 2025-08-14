using System.ComponentModel.DataAnnotations;
using Vegs.Models.PasswordValidation;

namespace Vegs.Models.RequestModel
{
    public class SignInRequestModel
    {
        [Required]
        public string FirstName { get; set; } =default!;
        [Required]
        public string LastName { get; set; } = default!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [PasswordComplexity]
        public string Password { get; set; } =default!;

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = default!;

        [Required]
        public required string PhoneNumber { get; set; }

        public Guid UserId { get; set; } = Guid.NewGuid();

    }
}
