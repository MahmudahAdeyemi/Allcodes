using Quran.DTOs;
using Quran.Models.Entities;

namespace Quran.ResponseModel
{
    public class GetInstructorResponseModel : BaseResponse
    {
        public InstructorDTO Data { get; set; }
        public List<Class> Classes { get; set; } = new List<Class>();
    }
}
