using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class ClassResponseModel : BaseResponse
    {
        public List<ClassDTO> Data { get; set; } = new List<ClassDTO>();
    }
}
