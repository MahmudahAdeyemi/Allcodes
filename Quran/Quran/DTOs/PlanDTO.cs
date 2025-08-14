using Quran.Models.Entities;

namespace Quran.DTOs
{
    public class PlanDTO
    {
        public ReadingPlans Plan { get; set; }
        public int CompletedDays { get; set; }
        public int TotalDays { get; set; }
    }
}
