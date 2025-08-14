namespace Quran.Models.Entities
{
    public class SearchHistory
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Query { get; set; }
        public bool SearchAll { get; set; }
        public DateTime SearchedAt { get; set; }
        public string ResultJson { get; set; }
    }
}
