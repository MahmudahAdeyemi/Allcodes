using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface ISubscriptionService
    {
        Task<bool> CanSubscribe();
        Task<BaseResponse> UpdateSubscription(string reference, SubscriptionType type);
        Task<bool> CanUpgradeAsync();
        Task<BaseResponse> CanUserCreatePlan();
        Task<BaseResponse> CanUserBookLiveClass();
        Task<BaseResponse> VerifySubscription(VerifySubscriptionRequestModel model);
        Task<PaymentResponseModel> InitializePayment(SubscriptionType subscriptionType);
    }
}