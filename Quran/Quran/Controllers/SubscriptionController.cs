using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;

namespace Quran.Controllers
{
    public class SubscriptionController : BaseController
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionController(ISubscriptionService subscriptionService) : base(subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        public IActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> Verify(string reference, string type)
        {
            var model = new VerifySubscriptionRequestModel
            {
                Reference = reference,
                Type = type
            };

            var response = await _subscriptionService.VerifySubscription(model);

            if (response.Status)
                return View("Success");
            else
                return View("Failure");
        }
        public async Task<IActionResult> Success()
        {
            ViewBag.Message = "Payment was successful.";
            return View();
        }

        public async Task<IActionResult> Failure()
        {
            ViewBag.Message =  "Payment failed. Please try again.";
            return View();
        }
        [HttpGet]
        public IActionResult Start()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Subscribe(SubscriptionType type)
        {
            //int amount = type == SubscriptionType.FullAccess ? 5000 : 2000;

            var redirectUrl = await _subscriptionService.InitializePayment(type);
            if (redirectUrl.AuthorizationUrl == null)
                return View("Error");

            return Redirect(redirectUrl.AuthorizationUrl);
        }
        public async Task<IActionResult> Upgrade()
        {
            var redirectUrl = await _subscriptionService.InitializePayment(SubscriptionType.FullAccess);
            if (redirectUrl?.AuthorizationUrl == null)
            {
                return View("Error");
            }

            return Redirect(redirectUrl.AuthorizationUrl);
        }
        //[HttpPost]
        //public async Task<IActionResult> StartSubscription(S model)
        //{
        //    var response = await _subscriptionService.InitializePayment( model);
        //    if (response.Status)
        //    {
        //        return Redirect(response.AuthorizationUrl); 
        //    }

        //    ViewBag.Error = "Unable to start subscription. Please try again.";
        //    return View("Start", model);
        //}
    }
    
}
