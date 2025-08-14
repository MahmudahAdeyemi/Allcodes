using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IUserService
    {
        Task<BaseResponse> LogOut();
        Task<MyUser> GetUserByIdAsync(string id);
        Task<MyUser> GetUserByEmailAsync(string email);
        Task<LoginResponseModel> LoginUser(LoginRequestModel model);
        Task<BaseResponse> RegisterUserAsync(AddUserRequestModel model);
        Task<BaseResponse> ChangePassword(ChangePasswordRequestModel model);

    }
}