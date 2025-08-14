using Quran.Models.Entities;

namespace Quran.ResponseModel
{
    public class LoginResponseModel : BaseResponse
    {
        public Role Role { get; set; }
    }
}
