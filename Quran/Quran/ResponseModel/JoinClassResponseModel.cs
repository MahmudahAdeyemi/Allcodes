namespace Quran.ResponseModel
{
    public class JoinClassResponseModel : BaseResponse
    {
        public string MeetingLink { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
