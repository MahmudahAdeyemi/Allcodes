using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class SearchHistoryResponseModel : BaseResponse
    {
        public List<SearchHistoryDTO> Data { get; set; } = [];
    }
}
