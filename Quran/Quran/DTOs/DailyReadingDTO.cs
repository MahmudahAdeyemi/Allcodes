namespace Quran.DTOs
{
    public class DailyReadingDTO
    {
        public int Id {  get; set; }
        public int VerseNo {  get; set; }
        public int VerseId { get; set; }
        public int ChapterId { get; set; }
        public string ChapterName { get; set; }
        public string Verse { get; set; }
        public string Meaning { get; set; }

        public string VerseKey { get; set; }
    }
}
