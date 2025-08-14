using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IBookmarkService
    {
        Task<BaseResponse> AddBookmark(AddBookmarkRequestModel model);
        Task<VerseResposeModel> GetVersesThatAreBookmarked();
        Task<BaseResponse> RemoveBookmark(string verseKey);
    }
}