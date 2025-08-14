namespace Quran.Models.Entities
{
    public class ReadingPlanDay
    {
        public int Id { get; set; }
        public string ReadingPlanId { get; set; }
        public DateTime Date { get; set; }

        public int StartVerseId { get; set; } 
        public int EndVerseId { get; set; }
        public bool IsCompleted { get; set; }

        public ReadingPlans ReadingPlan { get; set; }
    }
}
