using Quran.ResponseModel;

namespace Quran.RequestModel
{
    public class PlayAudioResponseModel : BaseResponse
    {
        public string AudioUrl { get; set; }
        public string Reciter { get; set; }
    }
}
