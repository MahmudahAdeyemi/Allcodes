using Microsoft.AspNetCore.Mvc;
using Nest;
using Quran.DTOs;
using Quran.Implementation.Services;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Threading.Tasks;

namespace Quran.Controllers
{
    public class ReadingController : BaseController
    {
        private readonly IChaptersService _chaptersService;
        private readonly IElasticClient _elasticClient;
        public ReadingController(IChaptersService chaptersService, IElasticClient elasticClient, ISubscriptionService subscriptionService) : base(subscriptionService)
        {
            _chaptersService = chaptersService;
            _elasticClient = elasticClient;
        }

        [HttpGet]
        public async Task<IActionResult> Chapters(int page = 1)
        {
            var response = await _chaptersService.GetAllChaptersAsync();
            var modifiedResponse = response.Data.Skip((page - 1) * 10).Take(10).ToList();
            response.CurrentPage = page;
            response.Data = modifiedResponse;
            return View(response);
        }

        [Route("Reading/Verses/{Id:int}/{page:int?}")]
        [HttpGet]
        public async Task<IActionResult> Verses(int Id, int page = 1, string reciterId = "1")
        {
            var response = await _chaptersService.GetVersesByChapter(Id);

            int totalVerseCount = response.Data.Count;
            int pageSize = 10;

            var modifiedResponse = response.Data.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            response.Data = modifiedResponse;
            response.CurrentPage = page;
            response.TotalPages = (int)Math.Ceiling((double)totalVerseCount / pageSize);
            response.SelectedReciterId = int.Parse(reciterId);
            if (!string.IsNullOrEmpty(reciterId))
            {
                response.audioUrl = await _chaptersService.GetAudio(reciterId, Id);
            }

            return View(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetVersesPage(int chapterId, int page = 1)
        {
            var response = await _chaptersService.GetVersesByChapter(chapterId);
            var paged = response.Data.Skip((page - 1) * 10).Take(10).ToList();

            return PartialView("_VersesPartial", paged);
        }
        [HttpGet]
        public async Task<IActionResult> GetChapterAudio(int chapterId, string reciterId)
        {
            var audioUrl = await _chaptersService.GetAudio(reciterId, chapterId);
            return Json(new { audioUrl });
        }

        //[HttpGet]
        //public async Task<IActionResult> PlayAudio(string reciterid, int chapterNo, int page)
        //{
        //    string audioUrl = await _chaptersService.GetAudio(reciterid, chapterNo);

        //    return RedirectToAction("Verses", new
        //    {
        //        Id = chapterNo,
        //        page = page,
        //        audioUrl = audioUrl
        //    });
        //}
        public async Task<IActionResult> SearchChapter(int Id, string query, int page = 1, bool searchAll = false)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            SearchResponseModel model = new();

            if (!string.IsNullOrEmpty(query) && searchAll)
            {
                model = await _chaptersService.SearchAllChapters(query, page);

            }
            else
            {
                model = await _chaptersService.SearchChapter(Id, query, page);

            }
            var grouped = model.Data
               .GroupBy(x => x.ChapterName)
               .ToDictionary(g => g.Key, g => g.ToList());

            ViewBag.Query = query;
            ViewBag.Page = page;
            ViewBag.HasNextPage = model.Data.Count > page * 10;
            ViewBag.SearchAll = searchAll;

            return View(grouped);
        }
        [HttpGet]
        public async Task<IActionResult> IndexAllChaptersToElastic()
        {
            var chapter = await _chaptersService.GetAllChaptersAsync();
            for (int chapterNo = 114; chapterNo <= 114; chapterNo++)
            {
                var verses = await _chaptersService.GetVersesByChapter(chapterNo);
                var bulkIndexResponse = await _elasticClient.BulkAsync(b => b
                    .Index("quran-verses")
                    .IndexMany(verses.Data.Select(v => new VerseElasticModel
                    {
                        ChapterName = chapter.Data.SingleOrDefault(c => c.Id == chapterNo)?.SimpleName ?? string.Empty,
                        VerseKey = v.VerseKey,
                        ChapterId = verses.ChapterNo,
                        Text = v.Verse,
                        Translation = v.Meaning,
                        VerseNumber = int.Parse((v.VerseKey.Split(':')[1])) ,
                        Id = v.VerseId,
                        Tafsir = v.Tafsir
                    }))
                );


                if (bulkIndexResponse.Errors)
                {
                    Console.WriteLine($"Error indexing chapter {chapterNo}");
                }
            }

            return Ok("Indexing completed.");
        }
        //[HttpDelete]
        //public async Task<IActionResult> DeleteElastic()
        //{
        //    var response = await _elasticClient.DeleteByQueryAsync<VerseElasticModel>(d => d
        //    .Index("quran_verses")
        //    .Query(q => q
        //        .Term(t => t.VerseKey, "11:5") // Example: delete all verses in Chapter 5
        //    )
        //    );
        //    return Ok();
        //}
    }

}
