using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class QuranChapter
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("revelation_place")]
        public string RevelationPlace {  get; set; }
        [JsonPropertyName("revelation_order")]
        public int RevelationOrder {  get; set; }
        [JsonPropertyName("bismillah_pre")]
        public bool HasBismillah {  get; set; }
        [JsonPropertyName("name_simple")]
        public string SimpleName { get; set; }
        [JsonPropertyName("name_complex")]
        public string ComplexName {  get; set; }
        [JsonPropertyName("name_arabic")]
        public string ArabicName {  get; set; }
        [JsonPropertyName("verses_count")]
        public int VerseCount {  get; set; }
        [JsonPropertyName("translated_name")]
        public Language Meaning { get; set; }
        [JsonPropertyName("pages")]
        public int[] Pages { get; set; }    

    }

    public class QuranChapterResponse
    {
        [JsonPropertyName("chapters")]
        public List<QuranChapter> Chapters { get; set; } = [];
    }
}
