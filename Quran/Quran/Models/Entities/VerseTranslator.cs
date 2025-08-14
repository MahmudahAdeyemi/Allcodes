using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class VerseTranslator
    {
        [JsonPropertyName("text")]
        public string Translation { get; set; }
        [JsonPropertyName("language_name")]
        public string Language { get; set; }
    }
}
