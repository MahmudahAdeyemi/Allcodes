using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class Verse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("position")]
        public int Position { get; set; }
        [JsonPropertyName("audio_url")]
        public string AudioUrl { get; set; }
        [JsonPropertyName("char_type_name")]
        public string CharType { get; set; }
        [JsonPropertyName("code_v1")]
        public string VerseCode { get; set; }
        
        [JsonPropertyName("line_number")]
        public int LineNumber { get; set; }
        [JsonPropertyName("text")]
        public string Text { get; set; }
        [JsonPropertyName("translation")]
        public VerseTranslator Translation { get; set; }
        [JsonPropertyName("transliteration")]
        public VerseTransliterator Transliteration { get; set; }
    }
}
