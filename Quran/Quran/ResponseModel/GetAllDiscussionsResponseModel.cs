using Quran.DTOs;
using Quran.Models.Entities;

namespace Quran.ResponseModel
{
    public class GetAllDiscussionsResponseModel : BaseResponse
    {
        public List<DiscussionDTO> Data { get; set; } = [];
    }
}
