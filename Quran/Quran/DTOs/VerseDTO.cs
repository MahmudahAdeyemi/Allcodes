namespace Quran.DTOs
{
    public class VerseDTO
    {
        public int Id { get; set; }
        public int VerseId { get; set; }
        public string Verse {  get; set; }
        public string Meaning { get; set; }

        public string VerseKey { get; set; }
        public string Tafsir { get; set; }
    }
}
