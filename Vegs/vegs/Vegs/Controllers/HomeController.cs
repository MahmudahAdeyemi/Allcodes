using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;
using Vegs.Service;

namespace Vegs.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;
        private readonly IOrderService _orderService;
        private readonly IWalletService _walletService;
        private readonly IProductService _productService;

        private const string AdminWalletId = "f4587-3457-213456-2ui45";
        public HomeController(ILogger<HomeController> logger, IUserService userService
            ,IWalletService walletService, IOrderService orderService,IProductService productService)
        {
            _logger = logger;
            _userService = userService;
            _orderService = orderService;
            _walletService = walletService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginRequestModel model)
        {
            if (ModelState.IsValid)
            {
                Admin admin = new Admin();
                admin.Email = "Kay@gmail.com";
                admin.Password = "1234$@";
                var user = _userService.Login(model);


                if (model.Email == admin.Email && model.Password == admin.Password)
                {

                    return RedirectToAction("Index", "Admin");
                }


                return RedirectToAction("Index", "Home");


            }

            return View(model);
        }


        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignIn(SignInRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                try
                {
                    _userService.SignIn(model);

                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddFunds(Guid walletId, decimal amount)
        {
            if (amount <= 0)
            {
                ModelState.AddModelError("Amount", "Amount must be greater than zero.");
                return View();
            }

            await _walletService.AddFundsAsync(walletId, amount);
            return RedirectToAction("WalletDetails", new { walletId });
        }

       
        [HttpGet]
        public async Task<IActionResult> WalletDetails(Guid walletId)
        {
            var wallet = await _walletService.GetWalletDetailsAsync(walletId);
            if (wallet == null)
            {
                return NotFound();
            }
            return View(wallet);
        }

        
        [HttpGet]
        public async Task<IActionResult> GetBalance(Guid walletId)
        {
            var balance = await _walletService.GetBalanceAsync(walletId);
            return Json(new { Balance = balance });
        }
        [HttpGet]
        public IActionResult CreateWallet()
        {
           
            var userId = Guid.NewGuid();

         
            var wallet = _walletService.GetOrCreateWalletAsync(userId).Result;

            
            return View(wallet);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWallet(Guid userId)
        {
            try
            {
                
                var wallet = await _walletService.GetOrCreateWalletAsync(userId);

                
                return View("WalletDetails", wallet);
            }
            catch (Exception ex)
            {
                
                ViewBag.ErrorMessage = ex.Message;
                return View();
            }
        }


        [HttpPost]
        public async Task<IActionResult> Checkout(Guid userWalletId, decimal totalPrice)
        {
            
            var userBalance = await _walletService.GetBalanceAsync(userWalletId);
            if (userBalance < totalPrice)
            {
                ModelState.AddModelError("InsufficientFunds", "You don't have enough balance.");
                return View();
            }

           
            await _walletService.DeductFundsAsync(userWalletId, totalPrice);


            await _walletService.AddFundsAsync(Guid.Parse(AdminWalletId), totalPrice);


            await _orderService.CreateOrderAsync(userWalletId, totalPrice); 

            return RedirectToAction("OrderSuccess"); 
        }

        public async Task<IActionResult> OrderDetails(Guid orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        public async Task<IActionResult> RecentOrders(int count)
        {
            var orders = await _orderService.GetRecentOrdersAsync(count);
            return View(orders);
        }

       

        [HttpPost]
        public async Task<IActionResult> UpdateOrder(Order order)
        {
            if (ModelState.IsValid)
            {
                await _orderService.UpdateOrderAsync(order);
                return RedirectToAction("OrderDetails", new { orderId = order.Id });
            }
            return View(order);
        }
        [HttpGet]
        public IActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                ViewBag.Query = "";
                return View(new List<ProductResponse>());
            }

            var searchResults = _productService.Search(query);
            ViewBag.Query = query;
            return View(searchResults);
        }

        [HttpGet]
        public IActionResult Searches(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                ViewBag.Query = "";
                return View(new List<ProductResponse>());
            }

            var searchResults = _productService.Search(query);
            ViewBag.Query = query;
            return View(searchResults);
        }


        public async Task<IActionResult> DeleteOrder(Guid orderId)
        {
            await _orderService.DeleteOrderAsync(orderId);
            return RedirectToAction("RecentOrders", new { count = 5 }); 
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
