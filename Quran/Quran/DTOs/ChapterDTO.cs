namespace Quran.DTOs
{
    public class ChapterDTO
    {
        public int Id { get; set; }
        public string RevelationPlace { get; set; }
        public int RevelationOrder { get; set; }
        public bool HasBismillah { get; set; }
        public string SimpleName { get; set; }
        public string ArabicName { get; set; }
        public int VerseCount { get; set; }
        public string Language { get; set; }
        public string Meaning {  get; set; }
        public int StartPage { get; set; }
        public int EndPage { get; set; }

    }
}
