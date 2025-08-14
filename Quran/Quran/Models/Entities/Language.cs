using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class Language
    {
        [JsonPropertyName("language_name")]
        public string Name { get; set; }
        [JsonPropertyName("name")]
        public string Translation {  get; set; }
    }
}
