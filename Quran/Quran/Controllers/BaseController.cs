using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Quran.Interfaces.Services;
using System.Security.Claims;

namespace Quran.Controllers
{
    public class BaseController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;

        public BaseController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var isSubscribed = await _subscriptionService.CanSubscribe();
            var canUpgrade = await _subscriptionService.CanUpgradeAsync();
            ViewBag.IsSubscribed = isSubscribed;
            ViewBag.CanUpgrade = canUpgrade;
            ViewBag.IsFullUser = !isSubscribed && !canUpgrade;

            await next(); 
        }
    }
}
