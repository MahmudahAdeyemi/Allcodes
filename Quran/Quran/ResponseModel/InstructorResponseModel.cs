using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class InstructorResponseModel : BaseResponse
    {
        public List<InstructorDTO> Data { get; set; } = [];
    }
}
