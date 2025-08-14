using Quran.DTOs;

namespace Quran.ResponseModel
{
    public class ChatResponseModel : BaseResponse
    {
        public List<ChatDTO> Data { get; set; } = [];
    }
}
