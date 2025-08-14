using Microsoft.AspNetCore.Mvc;
using Nest;
using Quran.Implementation.Services;
using Quran.Interfaces.Services;
using Quran.RequestModel;
using System.Security.Claims;

namespace Quran.Controllers
{
    public class ChatController : BaseController
    {
        private readonly IChatService _chatService;
        private readonly ISubscriptionService _subscriptionService;
        public ChatController(IChatService chatService, ISubscriptionService subscriptionService) : base(subscriptionService)
        {
            _chatService = chatService;
            _subscriptionService = subscriptionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var canChat = await _subscriptionService.CanUserBookLiveClass();
            if (!canChat.Status)
            {
                TempData["Error"] = "You need to subscribe to full access to chat.";
                return RedirectToAction("Start", "Subscription");
            }
            var model = new ChatRequestModel();
            var messages = await _chatService.AskQuestion(model); 
            return View(messages);
        }
        [HttpPost]
        public async Task<IActionResult> Index(ChatRequestModel model)
        {

            var reply = await _chatService.AskQuestion(model);

            return View(reply);
        }
    }
}
