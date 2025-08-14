using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class VerseDetails
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("verse_number")]
        public int VerseNumber {  get; set; }
        [JsonPropertyName("verse_key")]
        public string VerseKey {  get; set; }
        [JsonPropertyName("hizb_number")]
        public int HizbNumber {  get; set; }
        [JsonPropertyName("rub_el_hizb_number")]
        public int RubElHizbNumber { get; set; }
        [JsonPropertyName("ruku_number")]
        public int RukuNumber {  get; set; }
        [JsonPropertyName("manzil_number")]
        public int ManzilNumber {  get; set; }
        [JsonPropertyName("sajdah_number")]
        public int? SajdahNumber {  get; set; }
        [JsonPropertyName("page_number")]
        public int PageNumber {  get; set; }
        [JsonPropertyName("juz_number")]
        public int JuzNumber {  get; set; }
        [JsonPropertyName("words")]
        public Verse[] Words { get; set; }
        public bool IsBookmarked { get; set; } 
    }
    public class Pagination
    {
        
        [JsonPropertyName("total_pages")]
        public int TotalPages { get; set; }
    }
    public class ListOfVerses
    {
        [JsonPropertyName("verses")]
        public List<VerseDetails> Verses { get; set; } = [];
        [JsonPropertyName("pagination")]
        public Pagination Pages { get; set; }
    }
}
