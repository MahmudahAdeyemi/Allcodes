using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class RecitersResponseModel : BaseResponse
    {
        public List<ReciterDTO> Data { get; set; } = [];

    }
}
