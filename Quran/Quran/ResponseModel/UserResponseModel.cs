using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class UserResponseModel : BaseResponse
    { 
        public List<UserDTO> Data { get; set; } = [];
        }
}
