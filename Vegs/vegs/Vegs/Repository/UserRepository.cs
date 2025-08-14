using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public UserRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public User AddUser(User user)
        {
            _applicationDbContext.Users.Add(user);
            _applicationDbContext.SaveChanges();
            return user;
        }

        public User GetUserByEmail(string email)
        {
            User? users = _applicationDbContext.Users
                .FirstOrDefault(e => e.Customers.Any(e => e.Email == email));
            return users;
        }

        public User GetUserById(Guid userId)
        {
            User? user = _applicationDbContext.Users.FirstOrDefault(u => u.Id == userId);
            return user;
        }

        public User UpdateUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}
