using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Quran.DTOs;
using Quran.Models.Entities;

namespace Quran.ResponseModel
{
    public class DailyReadingResponseModel : BaseResponse
    {
        public List<DailyReadingDTO> Data { get; set; }
        public ReadingPlanDay Plan { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string PlanId { get; set; }
        public string PlanTitle { get; set; }
        public bool IsCompleted { get; set; }


    }
}
