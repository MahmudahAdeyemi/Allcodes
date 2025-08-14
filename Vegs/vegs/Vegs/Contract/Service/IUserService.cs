using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Contract.Service
{
    public interface IUserService
    {
        User Login(LoginRequestModel model);
        void SignIn(SignInRequestModel model);
        void SetupAdmin();
    }
}
