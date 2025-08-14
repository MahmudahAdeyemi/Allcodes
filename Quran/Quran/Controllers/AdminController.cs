using Microsoft.AspNetCore.Mvc;
using Quran.Implementation.Services;
using Quran.Interfaces.Services;
using Quran.RequestModel;
using System.Threading.Tasks;

namespace Quran.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IInstructorService _instructorService;

        public AdminController(IInstructorService instructorService,IAdminService adminService)
        {
            _instructorService = instructorService;
            _adminService = adminService;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> InstructorList()
        {
            var instructors = await _instructorService.GetAllInstructorsAsync();
            return View(instructors);
        }
        [HttpPost]
        public async Task<IActionResult> ToggleInstructorStatus(int id)
        {
            await _instructorService.ToggleStatusAsync(id);
            return RedirectToAction("InstructorList");
        }
        [HttpGet]
        public IActionResult CreateInstructor()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateInstructor(AddInstructorRequestModel model)
        {
            var response = await _instructorService.AddInstructor(model);
            if (response.Status)
            {
                return RedirectToAction("InstructorList");
            }
            ViewBag.InstructorError = response.Message;
            return View(model);
        }
        public async Task<IActionResult> Dashboard()
        {
            var response = await _adminService.Dashboard();
            ViewBag.InstructorCount = response.TotalInstructors;
            ViewBag.LiveClassCount = response.TotalClasses;
            ViewBag.UserCount = response.TotalUsers;
            return View(response);
        }
        public async Task<IActionResult> UserList()
        {
            var users =await _adminService.GetAllUsers();
            return View(users);
        }


        public async Task<IActionResult> LiveClassList()
        {
            var classes = await _adminService.GetAllLiveClasses();
            return View(classes);
        }

    }
}
