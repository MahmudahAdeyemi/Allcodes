using Quran.Models.Entities;

namespace Quran.ResponseModel
{
    public class DashboardResponseModel : BaseResponse
    {
        public bool IsSubscribed {  get; set; }
        public ReadingPlans Plan { get; set; }
        public int Completd { get; set; }
        public int Total { get; set; }
        public int Progress { get; set; }
    }
}
