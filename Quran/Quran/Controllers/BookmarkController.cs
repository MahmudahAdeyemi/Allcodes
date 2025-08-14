using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Quran.Interfaces.Services;
using Quran.RequestModel;

namespace Quran.Controllers
{
    public class BookmarkController : BaseController
    {
        private readonly IBookmarkService _bookmarkService;
        public BookmarkController(IBookmarkService bookmarkService,ISubscriptionService subscriptionService) : base(subscriptionService)
        {
            _bookmarkService = bookmarkService;
        }

        [HttpPost]
        public async Task<IActionResult> AddBookmark(string Versekey, string Verse, string Meaning,int Id,int page)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            var model = new AddBookmarkRequestModel
            {
                VerseKey = Versekey,
                Verse = Verse,
                Meaning = Meaning
            };
            await _bookmarkService.AddBookmark(model);
            return RedirectToAction("Verses", "Reading", new { Id, page });
        }

        [HttpGet]
        public async Task<IActionResult> ViewAllBookmarkedVerses()
        {
            var response = await _bookmarkService.GetVersesThatAreBookmarked();
            return View(response);
        }
        [HttpPost]
        public async Task<IActionResult> RemoveBookmark(string Versekey, int Id,int page)
        {
            await _bookmarkService.RemoveBookmark(Versekey);
            return RedirectToAction("Verses", "Reading", new { Id, page });
        }
    }
}
