using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Quran.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        private readonly UserManager<MyUser> _userManager;
        public UserController(IUserService userService, UserManager<MyUser> userManager)
        {
            _userService = userService;
            _userManager = userManager;
        }
        [HttpGet]
        public IActionResult RegisterUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterUser(AddUserRequestModel model)
        {
            var response =await _userService.RegisterUserAsync(model);
            if (!response.Status)
            {
                if (!response.Status)
                {
                    ViewBag.RegisterError = "Email already exist";
                    return View(model);
                }
            }
            return RedirectToAction("LoginUser");
        }

        [HttpGet]
        public async Task<IActionResult> LoginUser()
        {            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LoginUser(LoginRequestModel model)
        {
            var response = await _userService.LoginUser(model);
            if (!response.Status)
            {
                ViewBag.LoginError = "Invalid email or password";
                return View(model);
            }

            if (response.Role == Role.Admin)
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else if (response.Role == Role.Instructor)
            {
                return RedirectToAction("Dashboard", "Instructor");
            }

            return RedirectToAction("Dashboard", "ReadingPlan");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordRequestModel model)
        {
            var response = _userService.ChangePassword(model).Result;
            if (!response.Status)
            {
                return RedirectToAction("ChangePassword");
            }
            return RedirectToAction("LoginUser", "User");
        }
        public async Task<IActionResult> LogOut()
        {
            await _userService.LogOut();
            return RedirectToAction("Index", "Home");
        }

    }
}
