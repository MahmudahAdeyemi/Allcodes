using Microsoft.AspNetCore.Mvc.Rendering;
using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class VerseResposeModel : BaseResponse
    {
        public List<VerseDTO> Data { get; set; } = [];
        public List<string> BookmarkedVerseKeys { get; set; } = [];
        public int CurrentPage { get; set; }
        public int ChapterNo { get; set; }
        public int TotalPages { get; set; }
        public List<SelectListItem> Reciters { get; set; } = [];
        public string audioUrl { get; set; }
        public int SelectedReciterId { get; set; }
        public string? SearchQuery { get; set; }    
        public bool SearchAllChapters { get; set; }
    }
}
