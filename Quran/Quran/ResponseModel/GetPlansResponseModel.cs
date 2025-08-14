using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class GetPlansResponseModel : BaseResponse
    {
        public List<PlanDTO> Data { get; set; } = [];
    }
}
