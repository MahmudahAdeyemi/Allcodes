using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime;
using System.Security.Claims;
using System.Text;

namespace Quran.Implementation.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HttpClient _httpClient;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IConfiguration _configuration;
        private readonly PayStackSettings _settings;
        public SubscriptionService(ISubscriptionRepository subscriptionRepository, HttpClient httpClient, IOptions<PayStackSettings> settings, IHttpContextAccessor httpContextAccessor, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _subscriptionRepository = subscriptionRepository;
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _clientFactory = httpClientFactory;
            _settings = settings.Value;
            _configuration = configuration;
        }
        public async Task<bool> CanUpgradeAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var subscription = await _subscriptionRepository.GetSubscriptionByUserIdAsync(userId);
            return subscription != null && subscription.SubscriptionType == SubscriptionType.PlanOnly && subscription.ExpiryDate > DateTime.UtcNow;
        }
        public async Task<BaseResponse> UpdateSubscription(string reference, SubscriptionType type)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var subscription = await _subscriptionRepository.GetSubscriptionByUserIdAsync(userId);
            if (subscription == null)
            {
                subscription = new UserSubscription
                {
                    UserId = userId,
                    SubscriptionType = type,
                    SubscriptionDate = DateTime.Now.Date,
                    ExpiryDate = DateTime.Now.Date.AddMonths(1),
                    Reference = reference
                };
                await _subscriptionRepository.AddAsync(subscription);
                return new BaseResponse
                {
                    Message = "Sucessfully subscribed",
                    Status = true
                };
            }
            if (type == SubscriptionType.FullAccess && subscription.SubscriptionType != SubscriptionType.FullAccess)
            {
                subscription.SubscriptionType = SubscriptionType.FullAccess;
            }
            else if (subscription.SubscriptionType == SubscriptionType.None)
            {
                subscription.SubscriptionType = type;
            }
            subscription.SubscriptionDate = DateTime.Now.Date;
            subscription.ExpiryDate = DateTime.Now.Date.AddMonths(1);
            subscription.Reference = reference;
            await _subscriptionRepository.UpdateAsync(subscription);
            return new BaseResponse
            {
                Message = "Sucessfully renewed",
                Status = true
            };

        }
        public async Task<bool> CanSubscribe()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response =  await _subscriptionRepository.GetSubscriptionByUserIdAsync(userId);
            return response == null || response.SubscriptionType == SubscriptionType.None || response.ExpiryDate < DateTime.UtcNow;
        }
        public async Task<PaymentResponseModel> InitializePayment(SubscriptionType subscriptionType)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            string email = user?.FindFirstValue(ClaimTypes.Email);
            int amount = subscriptionType == SubscriptionType.FullAccess ? 5000 : 2000;
            var client = _clientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.SecretKey);
            var payload = new
            {
                email,
                amount = amount * 100,
                callback_url = $"https://localhost:7076/Subscription/Verify?type={subscriptionType.ToString().ToLower()}"
            };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.paystack.co/transaction/initialize", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<PayStackInitializationResponse>(json);
            if (result.Status == true)
            {
                var sub = new UserSubscription
                {
                    UserId = userId,
                    SubscriptionType = subscriptionType,
                    Reference = result.Data.Reference,
                    SubscriptionDate = DateTime.Now,
                    IsSubscribed = true,
                    ExpiryDate = DateTime.Now.AddDays(30)
                };
                var check = await _subscriptionRepository.GetSubscriptionByUserIdAsync(userId);
                if (check != null)
                {
                    check.SubscriptionType = subscriptionType;
                    await _subscriptionRepository.UpdateAsync(check);
                }
                else
                {
                    await _subscriptionRepository.AddAsync(sub);
                }
                return new PaymentResponseModel
                {
                    AuthorizationUrl = result.Data.AuthorizationUrl,
                    Message = "Payment sucessfully initialized",
                    Status = true
                };
            }
            return new PaymentResponseModel
            {
                Message = "Couldn't initialize payment",
                Status = false
            };
            
        }
        public async Task<BaseResponse> VerifySubscription(VerifySubscriptionRequestModel model)
        {
            var client = _clientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.SecretKey);
            var response = await client.GetAsync($"https://api.paystack.co/transaction/verify/{model.Reference}");
            if (!response.IsSuccessStatusCode)
            {
                return new BaseResponse
                {
                    Message = "Payment verification failed",
                    Status = false
                };
            }
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<PaystackResponse>(content);
            if (result.Status && result.Data.Status == "success")
            {
                var subType = model.Type == "full" ? SubscriptionType.FullAccess : SubscriptionType.PlanOnly;
                await UpdateSubscription(model.Reference, subType);
                return new BaseResponse
                {
                    Message = "Payment Sucessful",
                    Status = true
                };
            }
            return new BaseResponse
            {
                Message = "Transaction failed",
                Status = false
            };
        }
        public async Task<BaseResponse> CanUserCreatePlan()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return new BaseResponse
            {
                Message = "",
                Status = await _subscriptionRepository.CanUserCreatePlan(userId)
            };
        }
        public async Task<BaseResponse> CanUserBookLiveClass()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return new BaseResponse
            {
                Message = "",
                Status = await _subscriptionRepository.CanAccessLiveCoaching(userId)
            };
        }
    }
}
