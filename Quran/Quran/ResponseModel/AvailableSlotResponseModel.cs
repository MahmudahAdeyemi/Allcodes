using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class AvailableSlotResponseModel : BaseResponse
    {
        public List<AvailableSlotsDTO> Data { get; set; } = [];
    }
}
