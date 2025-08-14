using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class MissedPlanResponseModel : BaseResponse
    {
        public List<MissedPlanDTO> Data { get; set; } = [];
    }
}
