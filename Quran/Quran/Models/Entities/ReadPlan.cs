namespace Quran.Models.Entities
{
    public class ReadPlan
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ReadingPlanDayId { get; set; }
        public DateTime ReadAt { get; set; }

        public ReadingPlanDay ReadingPlanDay { get; set; }
    }
}
