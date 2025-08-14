using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class ViewAllChaptersResponseModel : BaseResponse
    {
        public List<ChapterDTO> Data { get; set; } = [];
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
