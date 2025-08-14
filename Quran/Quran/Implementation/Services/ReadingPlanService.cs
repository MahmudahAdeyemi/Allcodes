using Microsoft.EntityFrameworkCore;
using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Numerics;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;

namespace Quran.Implementation.Services
{
    public class ReadingPlanService : IReadingPlanService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IReadingPlanRepository _readingPlanRepository;
        private readonly IChaptersService _chaptersService;
        private readonly IDailyReadingPlanRepository _dailyReadingPlanRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        public ReadingPlanService(IHttpContextAccessor httpContextAccessor, IReadingPlanRepository readingPlanRepository, IChaptersService chaptersService, IDailyReadingPlanRepository dailyReadingPlanRepository,ISubscriptionRepository subscriptionRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _readingPlanRepository = readingPlanRepository;
            _chaptersService = chaptersService;
            _dailyReadingPlanRepository = dailyReadingPlanRepository;
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<GetPlanIdResponseModel> CreatePlan(CreatePlanRequestModel model)
        { 
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var plan = await _readingPlanRepository.GetPlanByTitle(model.Title, userId);
            if (plan != null)
            {
                return new GetPlanIdResponseModel()
                {
                    PlanId = null,
                    Message = "You have created a plan with this title",
                    Status = false
                };
            }
            ReadingPlans readingPlan = new ReadingPlans()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Title = model.Title,
                TotalDays = model.Totaldays,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(model.Totaldays),
                PlanDays = new List<ReadingPlanDay>()
            };
            int totalVerses = 6236;
            int versesPerDay = (int)(totalVerses / model.Totaldays);
            int currentVerse = 1;
            for (int i = 0; i < model.Totaldays; i++)
            {
                var day = new ReadingPlanDay
                {
                    Date = DateTime.Today.AddDays(i),
                    StartVerseId = currentVerse,
                    EndVerseId = Math.Min(currentVerse + versesPerDay - 1, totalVerses),
                    IsCompleted = false
                };

                readingPlan.PlanDays.Add(day);
                currentVerse = day.EndVerseId + 1;
            }
            await _readingPlanRepository.AddReadingPlanAsync(readingPlan);
            return new GetPlanIdResponseModel()
            {
                PlanId = readingPlan.Id,
                Message = "Sucessfully created",
                Status = true
            };

        }

        public async Task<BaseResponse> MarkAsRead(int planDayId)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new BaseResponse
                {
                    Status = false,
                    Message = "User not logged in"
                };
            }

            var alreadyRead = await _readingPlanRepository.AlreadyExist(userId, planDayId);

            if (!alreadyRead)
            {
                var readPlan = new ReadPlan()
                {
                    UserId = userId,
                    ReadingPlanDayId = planDayId,
                    ReadAt = DateTime.UtcNow
                };
                await _readingPlanRepository.AddReadPlans(readPlan);
            }

            return new BaseResponse
            {
                Status = true,
                Message = "Successfully marked as read"
            };
        }
        public async Task<DailyReadingResponseModel> GetPlan(string planId, int planDayId)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var plan = await _readingPlanRepository.GetPlan(userId, planId,planDayId);
            var verses = await _chaptersService.GetRangeOfVerses(plan.StartVerseId, plan.EndVerseId);


            return new DailyReadingResponseModel()
            {
                Data = verses,
                Plan = plan,
                TotalPages = (int)(verses.Count / 10) + 1,
                PlanId = planId,
                IsCompleted = plan.IsCompleted,
                PlanTitle = plan.ReadingPlan.Title,
                Message = "Sucessfully retrieved daily plan",
                Status = true
            };
        }
        public async Task<DailyReadingResponseModel> DailyPlan(string planId)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var plan = await _readingPlanRepository.GetDailyPlan(userId, planId);
            if (plan == null)
            {
                return new DailyReadingResponseModel()
                {
                    Data = null,
                    Message = "No plan found for today",
                    Status = false
                };
            }
            var check = await _readingPlanRepository.AlreadyExist(userId,plan.Id);
            if (check)
            {
                return new DailyReadingResponseModel()
                {
                    Data = null,
                    Message = "No plan found for today",
                    Status = false
                };
            }
            var verses = await _chaptersService.GetRangeOfVerses(plan.StartVerseId, plan.EndVerseId);
            
            
            return new DailyReadingResponseModel()
            {
                Data = verses,
                Plan = plan,
                TotalPages = (int)(verses.Count / 10) + 1,
                PlanId = planId,
                IsCompleted = plan.IsCompleted,
                PlanTitle = plan.ReadingPlan.Title,
                Message = "Sucessfully retrieved daily plan",
                Status = true
            };

        }
        public async Task<DashboardResponseModel> Dashboard()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _readingPlanRepository.GetLatestPlan(userId);
            var subscription =await _subscriptionRepository.GetSubscriptionByUserIdAsync(userId);
            bool isSubscribed = false;
            if (subscription != null)
            {
                isSubscribed = subscription.IsSubscribed;
            }
            
            if (response == null)
            {
                return new DashboardResponseModel()
                {
                    IsSubscribed = isSubscribed
                };
            }
            var completed = await _readingPlanRepository.GetReadPlans(userId);
            return new DashboardResponseModel()
            {
                IsSubscribed = isSubscribed,
                Plan = response,
                Completd =completed.Count,
                Total = response.TotalDays,
                Progress = (int)((completed.Count /response.TotalDays)*100)

                
            };

        }
        public async Task<MissedPlanResponseModel> MissedPlan()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _readingPlanRepository.GetMissedPlans(userId);
            var dtos = new List<MissedPlanDTO>();
            foreach (var item in response)
            {
                var dto = new MissedPlanDTO()
                {
                    Id = item.Id,
                    ReadingPlanId = item.ReadingPlanId,
                    Date = item.Date,
                    StartVerseId = item.StartVerseId,
                    EndVerseId = item.EndVerseId,
                    IsCompleted = item.IsCompleted,
                    Title = item.ReadingPlan.Title
                };
                dtos.Add(dto);
            }
            return new MissedPlanResponseModel()
            {
                Data = dtos,
                Message = "Sucessfully returned",
                Status = true
            };
        }
        public async Task<GetPlansResponseModel> GetAllPLans()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var plans = await _readingPlanRepository.GetAllPlans(userId);
            var complete = await _readingPlanRepository.GetReadPlans(userId);
            var planDTOs = plans.Select(p => new PlanDTO
            {
                Plan = p,
                CompletedDays = complete.Count,
                TotalDays = p.TotalDays
            }).ToList();
            return new GetPlansResponseModel()
            {
                Data = planDTOs,
                Message = "Sucessfully returned",
                Status = true
            };
        }
        
    }
}
