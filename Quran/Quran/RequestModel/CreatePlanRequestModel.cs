namespace Quran.RequestModel
{
    public class CreatePlanRequestModel
    {
        public string Title { get; set; }
        public int Totaldays { get; set; }
        public DateTime StartDate { get; set; }
    }
}
