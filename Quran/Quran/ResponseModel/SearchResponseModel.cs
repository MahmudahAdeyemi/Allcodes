using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class SearchResponseModel : BaseResponse
    {
        public List<SearchDTO> Data { get; set; } =[];
        public int TotalPages { get; set; }
    }
}
