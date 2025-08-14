using Quran.Models.Entities;
using Quran.ResponseModel;

namespace Quran.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task AddUserAsync(MyUser user);
        Task DeleteUserAsync(string id);
        Task<MyUser> GetUserByIdAsync(string id);
        Task<MyUser> GetUserByNameAsync(string name);
        Task<MyUser> GetUserByEmailAsync(string email);
        Task UpdateUserAsync(MyUser user);
    }
}