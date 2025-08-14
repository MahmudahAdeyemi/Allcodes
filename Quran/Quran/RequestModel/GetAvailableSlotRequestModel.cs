namespace Quran.RequestModel
{
    public class GetAvailableSlotRequestModel
    {
        public int InstructorId { get; set; }
        public DateTime Date { get; set; }
        public int Duration { get; set; }
    }
}
