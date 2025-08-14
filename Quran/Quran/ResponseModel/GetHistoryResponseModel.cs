using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class GetHistoryResponseModel : BaseResponse
    {
        public GetHistoryDTO Data { get; set; }
    }
}
