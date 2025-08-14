using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Vegs.Models.PasswordValidation
{
    public class PasswordComplexity : ValidationAttribute
    {
        public PasswordComplexity()
        {
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit, one special character, and be at least 8 characters long.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string password = value as string;


            if (string.IsNullOrWhiteSpace(password))
            {
                return new ValidationResult(ErrorMessage);
            }


            bool hasUpperCase = Regex.IsMatch(password, @"[A-Z]");
            bool hasLowerCase = Regex.IsMatch(password, @"[a-z]");
            bool hasDigit = Regex.IsMatch(password, @"\d");
            bool hasSpecialChar = Regex.IsMatch(password, @"[!@#$%^&*(),.?""':{}|<>]");
            bool isValidLength = password.Length >= 8;


            if (!(hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar && isValidLength))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
