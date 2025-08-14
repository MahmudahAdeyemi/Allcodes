using Microsoft.AspNetCore.Mvc;
using NETCore.MailKit.Core;
using Quran.Implementation.Services;
using Quran.Interfaces.Services;
using Quran.RequestModel;
using System.Numerics;

namespace Quran.Controllers
{
    public class ReadingPlanController : BaseController
    {
        private readonly IReadingPlanService _readingPlanService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly IInstructorService _instructorService;
        public ReadingPlanController(IReadingPlanService readingPlanService, ISubscriptionService subscriptionService, IInstructorService instructorService) : base(subscriptionService)
        {
            _readingPlanService = readingPlanService;
            _subscriptionService = subscriptionService;
            _instructorService = instructorService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var canCreatePlan = await _subscriptionService.CanUserCreatePlan();
            if (!canCreatePlan.Status)
            {
                TempData["Error"] = "You need a subscription to create more plans.";
                return RedirectToAction("Start", "Subscription");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(string title, int totalDays, DateTime startDate)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            CreatePlanRequestModel model = new CreatePlanRequestModel
            {
                Title = title,
                Totaldays = totalDays,
                StartDate = startDate
            };
            var response = await _readingPlanService.CreatePlan(model);
            if (!response.Status)
            {
                ViewBag.Error = response.Message;
                return View(model);
            }
            return RedirectToAction("DailyPlan", "ReadingPlan", new { id = response.PlanId });
        }
        public async Task<IActionResult> DailyPlan(string id, int page = 1)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            int pageSize = 10;
            var response = await _readingPlanService.DailyPlan(id);
            response.CurrentPage = page;
            if (response.Data == null || !response.Data.Any())
            {
                ViewBag.Message = "You don’t have a task for today. Either your plan hasn’t started yet or you've completed today’s reading.";
                return View("NoTaskToday");
            }
            var pagedData = response.Data.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            if (response.Plan == null)
            {
                return View("NoPlan");
            }
            response.Data = pagedData;
            return View(response);
        }
        public async Task<IActionResult> Missed(string id, int planId, int page = 1)
        {
            int pageSize = 10;
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("LoginUser", "User");
            var response = await _readingPlanService.GetPlan(id,planId);
            var pagedData = response.Data.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            response.Data = pagedData;
            return View(response);
        }
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id, string planId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            await _readingPlanService.MarkAsRead(id);
            return RedirectToAction("DailyPlan", new { id = planId });

        }
        public async Task<IActionResult> Dashboard()
        {

            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            var response = await _readingPlanService.Dashboard();
            var canUpgrade = await _subscriptionService.CanUpgradeAsync();
            ViewBag.IsSubscribed = response.IsSubscribed;
            ViewBag.CanUpgrade = canUpgrade;
            var fullUser = await _subscriptionService.CanUserCreatePlan();
            var activeInstructors = await _instructorService.GetAllActiveInstructorsAsync();
            ViewBag.InstructorCount = activeInstructors.Data.Count;
            //ViewBag.IsFullUser = fullUser.Status;
            if (response.Plan == null)
            {
                return View();
            }
            return View(response);
        }
        public async Task<IActionResult> MyPlans()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            var response = await _readingPlanService.GetAllPLans();
            return View(response);
        }
        public async Task<IActionResult> MissedPlans()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("LoginUser", "User");
            }
            var response = await _readingPlanService.MissedPlan();
            return View(response);
        }
    }
}
