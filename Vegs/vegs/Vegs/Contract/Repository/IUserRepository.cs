using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface IUserRepository
    {
        User AddUser(User user);
        User UpdateUser(User user);
        User GetUserById(Guid userId);
        User GetUserByEmail(string email);

        
    }
}
