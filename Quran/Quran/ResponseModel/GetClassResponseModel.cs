using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class GetClassResponseModel : BaseResponse
    {
        public ClassDTO Data { get; set; }
    }
}
