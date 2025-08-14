namespace Quran.DTOs
{
    public class MissedPlanDTO
    {
        public int Id { get; set; }
        public string ReadingPlanId { get; set; }
        public DateTime Date { get; set; }
        public string Title {  get; set; }
        public int StartVerseId { get; set; }
        public int EndVerseId { get; set; }
        public bool IsCompleted { get; set; }
    }
}
