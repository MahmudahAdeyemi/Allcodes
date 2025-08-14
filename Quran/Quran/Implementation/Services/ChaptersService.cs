using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Nest;
using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.ResponseModel;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
//using Newtonsoft.Json;

namespace Quran.Implementation.Services
{
    public class ChaptersService : IChaptersService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly string clientId;
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly SignInManager<MyUser> _signInManager;
        private readonly string clientSecret;
        private readonly IMemoryCache _memoryCache;
        private readonly IBookmarkedVersesRepository _bookmarkedVersesRepository;
        private readonly IElasticClient _elasticClient;
        private readonly IReadingPlanRepository _readingPlanRepository;
        private readonly IHistoryRepository _historyRepository;

        public ChaptersService(HttpClient httpClient, SignInManager<MyUser> signInManager, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository, IMemoryCache memoryCache, IBookmarkedVersesRepository bookmarkedVersesRepository,IElasticClient elasticClient, IReadingPlanRepository readingPlanRepository, IHistoryRepository historyRepository, IOptions<JsonSerializerOptions>  jsonOptions)
        {
            _httpClient = httpClient;
            clientId = "c8d54f03-0ddc-4518-b9b2-0e09e95bd13a";
            _signInManager = signInManager;
            clientSecret = "k_tNV-HoujfGSH6BpQgoaBv7ov";
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _memoryCache = memoryCache;
            _bookmarkedVersesRepository = bookmarkedVersesRepository;
            _elasticClient = elasticClient;
            _readingPlanRepository = readingPlanRepository;
            _historyRepository = historyRepository;
            _jsonOptions = jsonOptions.Value;
        }

        public async Task<string?> GetKeyAsync()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            var address = "https://oauth2.quran.foundation/oauth2/token";
            var data = new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("scope", "content")
            };

            var content = new FormUrlEncodedContent(data);
            byte[] bytes = Encoding.ASCII.GetBytes($"{clientId}:{clientSecret}");
            var apiKey = Convert.ToBase64String(bytes);
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {apiKey}");
            var response = await _httpClient.PostAsync(address, content);
            if (response != null && response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonSerializer.Deserialize<AccessTokenResponse>(responseString);
                return tokenResponse?.AccessToken;
            }
            return null;

        }
        public async Task<ViewAllChaptersResponseModel> GetAllChaptersAsync()
        {
            string cacheKey = "AllChaptersCacheKey";
            if (_memoryCache.TryGetValue(cacheKey, out List<ChapterDTO> chapterDTOs))
            {
                return new ViewAllChaptersResponseModel()
                {
                    Data = chapterDTOs,
                    TotalPages = ((int)(chapterDTOs.Count()) / 10) + 1,
                    Message = "Sucessfully returned",
                    Status = true
                };
            }
            var url = "https://apis.quran.foundation/content/api/v4/chapters";
            _httpClient.DefaultRequestHeaders.Clear();
            var key = await GetKeyAsync();
            _httpClient.DefaultRequestHeaders.Add("x-client-id", clientId);
            _httpClient.DefaultRequestHeaders.Add("x-auth-token", key);
            var response = await _httpClient.GetAsync(url);
            chapterDTOs = new List<ChapterDTO>();
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var chapters = JsonSerializer.Deserialize<QuranChapterResponse>(json);
                foreach (var item in chapters.Chapters)
                {
                    ChapterDTO chapterDTO = new ChapterDTO()
                    {
                        Id = item.Id,
                        RevelationPlace = item.RevelationPlace,
                        RevelationOrder = item.RevelationOrder,
                        HasBismillah = item.HasBismillah,
                        SimpleName = item.SimpleName,
                        ArabicName = item.ArabicName,
                        VerseCount = item.VerseCount,
                        Language = item.Meaning.Name,
                        Meaning = item.Meaning.Translation,
                        StartPage = item.Pages[0],
                        EndPage = item.Pages[1]
                    };
                    chapterDTOs.Add(chapterDTO);
                }
            }
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(60))
                .SetAbsoluteExpiration(TimeSpan.FromHours(3))
                .SetPriority(CacheItemPriority.Normal);
            _memoryCache.Set(cacheKey, chapterDTOs, cacheOptions);
            return new ViewAllChaptersResponseModel()
            {
                Data = chapterDTOs,
                TotalPages = ((int)(chapterDTOs.Count()) / 10) + 1,
                Message = "Sucessfully returned",
                Status = true
            };
        }
        
        public async Task<VerseResposeModel> GetVersesByChapter(int chapterNo)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            string cacheKey = $"VersesByChapter_{chapterNo}";
            var reciters = await GetReciters();
            var selectedItems = new List<SelectListItem>();
            foreach (var item in reciters.Data)
            {
                var selected = new SelectListItem()
                {
                    Value = item.Id.ToString(),
                    Text = item.Name
                };
                selectedItems.Add(selected);
            }
            if (_memoryCache.TryGetValue(cacheKey, out List<VerseDTO> verseDTOs))
            {
                return new VerseResposeModel()
                {
                    Data = verseDTOs,
                    BookmarkedVerseKeys = await _bookmarkedVersesRepository.GetAllBookmarkedVersesAsync(userId),
                    TotalPages = ((int)(verseDTOs.Count()) / 10) + 1,
                    ChapterNo= chapterNo,
                    Reciters = selectedItems,
                    Message = "Sucessfully returned",
                    Status = true

                };
            }
            
            var chapters = await GetAllChaptersAsync();
            var chapter = chapters.Data.First(x => x.Id == chapterNo);
            verseDTOs = new List<VerseDTO>();
            var response = await _elasticClient.SearchAsync<VerseElasticModel>(s => s
                .Size(1000)
                .Query(q => q
                    .Match(m => m
                        .Field(f => f.ChapterId)
                        .Query(chapterNo.ToString())
                    )));

            foreach (var item in response.Documents)
            {
                var dto = new VerseDTO
                {
                    Id = item.Id,
                    VerseId =item.Id,
                    Verse = item.Text,
                    Meaning = item.Translation,
                    VerseKey = item.VerseKey,
                    Tafsir = item.Tafsir
                };
                verseDTOs.Add(dto);
            }
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(60))
                .SetAbsoluteExpiration(TimeSpan.FromHours(3))
                .SetPriority(CacheItemPriority.Normal);
            _memoryCache.Set(cacheKey, verseDTOs, cacheOptions);

            return new VerseResposeModel()
            {
                Data = verseDTOs,
                BookmarkedVerseKeys = await _bookmarkedVersesRepository.GetAllBookmarkedVersesAsync(userId),
                TotalPages = ((int)(verseDTOs.Count()) / 10) + 1,
                ChapterNo = chapterNo,
                Reciters = selectedItems,
                Message = "Sucessfully returned",
                Status = true

            };
        }
        public async Task<List<DailyReadingDTO>> GetRangeOfVerses(int startId, int endId)
        {
            var dtos = new List<DailyReadingDTO>();
            int current = 0;
            var chapters = await GetAllChaptersAsync();
            for (int chapterNo = 1; chapterNo <= 114; chapterNo++)
            {
                var allverses = await GetVersesByChapter(chapterNo);
                
                foreach (var verse in allverses.Data)
                {
                    current++;
                    if (current >= startId && current <= endId)
                       
                    {
                        var verseNo = verse.VerseKey.ToString().Split(':').LastOrDefault();
                        int no = int.Parse(verseNo);
                        var dto = new DailyReadingDTO()
                        {
                            Id = verse.VerseId,
                            VerseNo = no,
                            VerseKey = verse.VerseKey,
                            VerseId = verse.VerseId,
                            Verse = verse.Verse,
                            Meaning = verse.Meaning,
                            ChapterId = chapterNo,
                            ChapterName = chapters.Data.FirstOrDefault(x => x.Id == chapterNo).SimpleName

                        };
                        dtos.Add(dto);
                    }
                    if (current == endId)
                    {
                        break;
                    }

                }
                if (current == endId)
                {
                    break;
                }
            }
            return dtos;
        }
        public async Task<RecitersResponseModel> GetReciters()
        {
            string cacheKey = $"RecitersKey";
            if (_memoryCache.TryGetValue(cacheKey, out List<ReciterDTO> recitersDTO))
            {
                return new RecitersResponseModel()
                {
                    Data = recitersDTO,
                    Message = "Sucessfully returned",
                    Status = true

                };
            }
            var key = await GetKeyAsync();
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("x-client-id", clientId);
            _httpClient.DefaultRequestHeaders.Add("x-auth-token", key);
            var url = $"https://apis.quran.foundation/content/api/v4/resources/chapter_reciters";
            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                recitersDTO = new List<ReciterDTO>();
                string json = await response.Content.ReadAsStringAsync();
                var reciters = JsonSerializer.Deserialize<Reciters>(json);
                foreach (var item in reciters.ListOfReciters)
                {
                    var dto = new ReciterDTO()
                    {
                        Id = item.Id,
                        Name = item.Name
                    };
                    recitersDTO.Add(dto);
                }
            }
            return new RecitersResponseModel()
            {
                Data = recitersDTO,
                Message = "Sucessfully returned",
                Status = true
            };
            
        }
        public async Task<string> GetAudio(string reciterId, int chapterNo)
        {
            int Id = int.Parse(reciterId);
            string cacheKey = $"Audiokey_{chapterNo}";
            if (_memoryCache.TryGetValue(cacheKey, out string audioUrl))
            {
                return audioUrl;
            }
            var key = await GetKeyAsync();
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("x-client-id", clientId);
            _httpClient.DefaultRequestHeaders.Add("x-auth-token", key);
            var url = $"https://apis.quran.foundation/content/api/v4/chapter_recitations/{Id}/{chapterNo}";
            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var audio = JsonSerializer.Deserialize<GetAudio>(json);
                var audioFile = audio.AudioFile;
                audioUrl =audioFile.AudioUrl;
            }
            return audioUrl;
        }
        public async Task<SearchResponseModel> SearchAllChapters(string query, int page)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _elasticClient.SearchAsync<SearchDTO>(s => s
            .Size(1000)
            .Query(q => q.MultiMatch(m => m
                    .Fields(f => f
                        .Field(v => v.Text)
                        .Field(v => v.Translation)
                    )
                    .Query(query)
                    .Fuzziness(Fuzziness.Auto)
                )));

            var json = JsonSerializer.Serialize(response.Documents, _jsonOptions);
            foreach (var item in response.Documents)
            {
                string[] parts = item.VerseKey.Split(':');
                item.ChapterId = int.Parse(parts[0]);
            }
            var history =  new SearchHistory()
            {
                UserId = userId,
                Query = query,
                SearchAll = true,
                SearchedAt = DateTime.UtcNow,
                ResultJson = json
            };
            await _historyRepository.AddHistory(history);

            return new SearchResponseModel()
            {
                Data = response.Documents.ToList().Skip((page - 1) * 10).Take(10).ToList(),
                TotalPages = (int)(response.Total)/10,
                Message = "Search results",
                Status = true
            };
        }
        public async Task<SearchResponseModel> SearchChapter(int chapterId, string query, int page)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await SearchAllChapters(query, page);
            var newResponse = response.Data
            .Where(item => item.ChapterId == chapterId)
            .ToList();  
            response.Data = newResponse;
            foreach (var item in response.Data)
            {
                item.ChapterId = chapterId;
            }
            var json = JsonSerializer.Serialize(newResponse, _jsonOptions);

            var history = new SearchHistory()
            {
                UserId = userId,
                Query = query,
                SearchAll = false,
                SearchedAt = DateTime.UtcNow,
                ResultJson = json
            };
            await _historyRepository.AddHistory(history);
            return response;
        }
        public async Task<GetHistoryResponseModel> GetHistory(int id)
        {
            
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _historyRepository.GetHistoryById(id);
            var resultList = JsonSerializer.Deserialize<List<SearchDTO>>(response.ResultJson, _jsonOptions);
            return new GetHistoryResponseModel()
            {
                Data = new GetHistoryDTO()
                {
                    Id = response.Id,
                    UserId = userId,
                    Query = response.Query,
                    SearchAll = response.SearchAll,
                    SearchedAt = response.SearchedAt,
                    Result = resultList
                },
                Message = "Sucessfully retirned",
                Status = true
            };
        }
        public async Task<SearchHistoryResponseModel> SearchHistory()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var history =await _historyRepository.GetAllHistory(userId);
            var dtos = new List<SearchHistoryDTO>();
            foreach (var item in history)
            {
                var dto = new SearchHistoryDTO()
                {
                    Id = item.Id,
                    UserId = userId,
                    Query = item.Query,
                    SearchAll = item.SearchAll,
                    SearchedAt = item.SearchedAt,
                    ResultJson = item.ResultJson
                };
                dtos.Add(dto);
            }
            return new SearchHistoryResponseModel()
            {
                Data = dtos,
                Message = "Sucessfully returned",
                Status = true
            };
        }
        public async Task<BaseResponse> ClearSearchHistory()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            await _historyRepository.ClearHistory(userId);
            return new BaseResponse()
            {
                Message = "Sucessfully cleared",
                Status = true
            };
        }
        public record AccessTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }
        }
    }
}
