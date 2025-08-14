using Microsoft.AspNetCore.Mvc;
using Quran.Interfaces.Services;

namespace Quran.Controllers
{
    public class InstructorController : Controller
    {
        private readonly IInstructorService _instructorService;

        public InstructorController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Dashboard()
        {
            var instructor =await _instructorService.GetInstructorByUserId();
            
            return View(instructor);
        }
    }
}
