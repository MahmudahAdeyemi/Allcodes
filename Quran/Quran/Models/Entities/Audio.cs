using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class Audio
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("audio_url")]
        public string AudioUrl { get; set; }
        [JsonPropertyName("chapter_id")]
        public int ChapterNo { get; set; }
    }
    public class GetAudio
    {
        [JsonPropertyName("audio_file")]
        public Audio AudioFile { get; set; }
    }
}
