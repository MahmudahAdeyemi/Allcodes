using Newtonsoft.Json;

namespace Quran.Models.Entities
{
    public class OpenAiMessage
    {
        [JsonProperty("role")]
        public string Role { get; set; }
        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class OpenAiRequest
    {
        [JsonProperty("model")]
        public string Model { get; set; }
        [JsonProperty("input")]
        public List<OpenAiMessage> Input { get; set; }
    }
    public class OpenAiContinuationRequest
    {
        [JsonProperty("model")]
        public string Model { get; set; }
        [JsonProperty("previous_response_id")]
        public string PreviousResponseId { get; set; }
        [JsonProperty("input")]
        public List<OpenAiMessage> Input { get; set; }
    }
}
