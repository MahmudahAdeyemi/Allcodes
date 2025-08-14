using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class SearchTranslation
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }
        [JsonPropertyName("resource_id")]
        public int ResourceId { get; set; }
    }
}
