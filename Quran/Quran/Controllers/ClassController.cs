using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Quran.Implementation.Services;
using Quran.Interfaces.Services;
using Quran.RequestModel;
using System.Security.Claims;

namespace Quran.Controllers
{
    public class ClassController : BaseController
    {
        private readonly IInstructorService _instructorService;
        private readonly IClassService _classService;
        private readonly ISubscriptionService _subscriptionService;

        public ClassController(IInstructorService instructorService, IClassService classService, ISubscriptionService subscriptionService) : base(subscriptionService)
        {
            _instructorService = instructorService;
            _classService = classService;
            _subscriptionService = subscriptionService;
        }

        public async Task<IActionResult> Index()
        {
            
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> PickInstructor()
        {
            var canChat = await _subscriptionService.CanUserBookLiveClass();
            if (!canChat.Status)
            {
                TempData["Error"] = "You need a full subscription to book a class.";
                return RedirectToAction("Start", "Subscription");
            }
            var instructors = await _instructorService.GetAllActiveInstructorsAsync();
            return View(instructors);
        }
        [HttpGet]
        public IActionResult PickDate(int instructorId)
        {
            ViewBag.InstructorId = instructorId;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ShowAvailableTimeSlots(int instructorId, DateTime date)
        {
            
            GetAvailableSlotRequestModel model = new GetAvailableSlotRequestModel
            {
                InstructorId = instructorId,
                Date = date
            };
            var slots = await _classService.GetAvailableSlot(model);
            ViewBag.InstructorId = model.InstructorId;
            ViewBag.Date = model.Date;
            return View(slots);
        }
        public async Task<IActionResult> Book(int instructorId, DateTime SelectedStart)
        {
            var canBookClass = await _subscriptionService.CanUserBookLiveClass();

            if (!canBookClass.Status)
            {
                TempData["Error"] = "You need a Full Access subscription to book a class.";
                return RedirectToAction("Start", "Subscription");
            }

            CreateClass model = new CreateClass
            {
                InstructorId = instructorId,
                ScheduledAt = SelectedStart
            };
            var response = await _classService.BookLiveClassAsync(model);
            var activeInstructors =await _instructorService.GetAllActiveInstructorsAsync();
            ViewBag.InstructorCount = activeInstructors.Data.Count;
            if (!response.Status)
            {
                TempData["Error"] = "Sorry, this time slot has already been booked. Try another.";
                return RedirectToAction("PickDate", new { instructorId });
            }

            TempData["Success"] = "Class booked successfully!";
            return RedirectToAction("MyClasses");
        }
        public async Task<IActionResult> MyClasses()
        {
            var response = await _classService.GetClassesByUserId();
            return View(response);
        }
        //[Authorize]
        //public async Task<IActionResult> Book()
        //{

        //    return View(); // Class booking form
        //}

        [HttpGet]
        public async Task<IActionResult> Join(int id)
        {
            var response = await _classService.Join(id);
            if (!response.Status)
            {
                return RedirectToAction("MyClasses");
            }
            if (DateTime.Now < response.StartTime)
            {
                ViewBag.Message = "⏳ Your class hasn't started yet. Please come back later.";
                return View("JoinMessage");
            }
            if (DateTime.Now > response.EndTime)
            {
                ViewBag.Message = "❌ This class has already ended. Missed classes are not refundable.";
                return View("JoinMessage");
            }
            return View(response);
        }
    }

}
