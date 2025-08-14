using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class SearchResults
    {
        [JsonPropertyName("verse_key")]
        public string Versekey { get; set; }
        [JsonPropertyName("verse_id")]
        public int VerseId { get; set; }
        [JsonPropertyName("text")]
        public string Text { get; set; }
        [JsonPropertyName("translations")]
        public SearchTranslation[] Translations { get; set; }

    }
    public class Search
    {
        [JsonPropertyName("results")]
        public List<SearchResults> Results { get; set; }
        [JsonPropertyName("query")]
        public string Query { get; set; }
        [JsonPropertyName("total_results")]
        public int TotalResults { get; set; }
    }
    public class SearchOutput
    {
        [JsonPropertyName("search")]
        public Search SearchResult {  get; set; }
    }
}
