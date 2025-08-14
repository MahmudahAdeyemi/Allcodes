using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Quran.DTOs;
using Quran.Interfaces.Services;

namespace Quran.Controllers
{
    public class SearchController : BaseController
    {
        private readonly IChaptersService _chaptersService;

        public SearchController(IChaptersService chaptersService, ISubscriptionService subscriptionService):base(subscriptionService)
        {
            _chaptersService = chaptersService;
        }
        [HttpGet]
        public async Task<IActionResult> SearchHistory()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("LoginUser", User);
            var response = await _chaptersService.SearchHistory();
            return View(response);
        }
        [HttpGet]
        public async Task<IActionResult> ViewPastResult(int id)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("LoginUser", User);
            var response = await _chaptersService.GetHistory(id);

            var grouped = response.Data.Result
                .GroupBy(x => x.ChapterName)
                .ToDictionary(g => g.Key, g => g.ToList());

            ViewBag.Query = response.Data.Query;
            ViewBag.IsSnapshot = true;
            return View("~/Views/Reading/SearchChapter.cshtml", grouped);
        }
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearSearchHistory()
        {
            await _chaptersService.ClearSearchHistory();
            return RedirectToAction("SearchHistory");
        }
    }
}
