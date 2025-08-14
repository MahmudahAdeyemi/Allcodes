namespace Quran.DTOs
{
    public class GetHistoryDTO
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Query { get; set; }
        public bool SearchAll { get; set; }
        public DateTime SearchedAt { get; set; }
        public List<SearchDTO> Result { get; set; } = [];
    }
}
