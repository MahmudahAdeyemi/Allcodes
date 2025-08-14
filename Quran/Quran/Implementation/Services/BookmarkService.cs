using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Security.Claims;

namespace Quran.Implementation.Services
{
    public class BookmarkService : IBookmarkService
    {
        private readonly IBookmarkedVersesRepository _bookmarkedVersesRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BookmarkService(IBookmarkedVersesRepository bookmarkedVersesRepository, IHttpContextAccessor httpContextAccessor)
        {
            _bookmarkedVersesRepository = bookmarkedVersesRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse> AddBookmark(AddBookmarkRequestModel model)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            BookmarkedVerses bookmark = new BookmarkedVerses
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                VerseKey = model.VerseKey,
                Verse = model.Verse,
                Meaning = model.Meaning
            };
            await _bookmarkedVersesRepository.AddBookmarkAsync(bookmark);
            return new BaseResponse()
            {
                Message = "Sucessfully bookmarked",
                Status = true
            };
        }
        public async Task<BaseResponse> RemoveBookmark(string verseKey)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookmarkedVerse = await _bookmarkedVersesRepository.GetByBookmarkedByVerseKeyAsync(verseKey, userId);
            if (bookmarkedVerse == null)
            {
                return new BaseResponse()
                {
                    Message = "Bookmark not found",
                    Status = false
                };
            }
            await _bookmarkedVersesRepository.DeleteBookmarkAsync(verseKey, userId);
            return new BaseResponse()
            {
                Message = "Sucessfully removed bookmark",
                Status = true
            };
        }
        public async Task<VerseResposeModel> GetVersesThatAreBookmarked()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);

            var bookmarkedVerses = await _bookmarkedVersesRepository.GetBookmarkedVerses(userId);
            if (bookmarkedVerses.Count == 0)
            {
                return new VerseResposeModel()
                {
                    Data = [],
                    BookmarkedVerseKeys = [],
                    Message = "No bookmarked verses found",
                    Status = false
                };
            }

            List<VerseDTO> verseDTOs = [];
            foreach (var item in bookmarkedVerses)
            {
                VerseDTO dto = new VerseDTO();
                dto.Verse = item.Verse;
                dto.Meaning = item.Meaning;
                verseDTOs.Add(dto);
            }
            return new VerseResposeModel()
            {
                Data = verseDTOs,
                Message = "Sucessfully returned",
                Status = true

            };
        }
    }
}
