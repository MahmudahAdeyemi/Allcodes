using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IReadingPlanService
    {
        Task<GetPlanIdResponseModel> CreatePlan(CreatePlanRequestModel model);
        Task<DailyReadingResponseModel> DailyPlan(string planId);
        Task<BaseResponse> MarkAsRead(int id);
        Task<DashboardResponseModel> Dashboard();
        Task<DailyReadingResponseModel> GetPlan(string planId, int planDayId);
        Task<GetPlansResponseModel> GetAllPLans();
        Task<MissedPlanResponseModel> MissedPlan();
    }
}