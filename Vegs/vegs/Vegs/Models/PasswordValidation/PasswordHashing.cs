namespace Vegs.Models.PasswordValidation
{
    public interface IPasswordHashers
    {
        string HashPassword(string password);
        bool VerifyPassword(string hashedPassword, string providedPassword);
    }
}
