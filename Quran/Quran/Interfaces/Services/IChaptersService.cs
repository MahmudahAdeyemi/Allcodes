using Microsoft.AspNetCore.Mvc.RazorPages;
using Quran.DTOs;
using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IChaptersService
    {
        Task<ViewAllChaptersResponseModel> GetAllChaptersAsync();
        Task<string?> GetKeyAsync();
        Task<string> GetAudio(string reciterId, int chapterNo);
        Task<VerseResposeModel> GetVersesByChapter(int chapterNo);
        Task<GetHistoryResponseModel> GetHistory(int id);
        Task<SearchResponseModel> SearchChapter(int chapterId, string query, int page);
        Task<SearchHistoryResponseModel> SearchHistory();
        Task<SearchResponseModel> SearchAllChapters(string query, int page);
        Task<List<DailyReadingDTO>> GetRangeOfVerses(int startId, int endId);
        Task<BaseResponse> ClearSearchHistory();
    }
}