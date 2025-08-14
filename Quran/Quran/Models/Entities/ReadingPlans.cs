namespace Quran.Models.Entities
{
    public class ReadingPlans
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public int TotalDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<ReadingPlanDay> PlanDays { get; set; } = [];
    }
}
