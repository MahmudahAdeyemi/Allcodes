using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class VerseTransliterator
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }
        [JsonPropertyName("language_name")]
        public string Language { get; set; }
    }
}
