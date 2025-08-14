using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class Tafsir
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }
    }
    public class GetTafsir
    {
        [JsonPropertyName("tafsir")]
        public Tafsir Tafsir { get; set; }
    }
}
