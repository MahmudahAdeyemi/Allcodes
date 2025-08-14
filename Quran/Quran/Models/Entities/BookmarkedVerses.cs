namespace Quran.Models.Entities
{
    public class BookmarkedVerses
    {
        public string Id { get; set; }
        public MyUser User { get; set; }
        public string UserId { get; set; }
        public string VerseKey { get; set; }
        public string Verse {  get; set; }
        public string Meaning { get; set; }
    }
}
