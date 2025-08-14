namespace Quran.Models.Entities
{
    public class VerseElasticModel
    {
        public int Id { get; set; }
        public string VerseKey { get; set; }
        public int ChapterId { get; set; }
        public string ChapterName { get; set; }
        public string Text { get; set; }
        public string Translation { get; set; }
        public int VerseNumber { get; set; }
        public string Tafsir {  get; set; }
    }
}
