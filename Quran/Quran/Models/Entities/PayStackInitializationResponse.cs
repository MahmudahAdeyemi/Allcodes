using Newtonsoft.Json;
namespace Quran.Models.Entities
{
    public class PayStackInitializationResponse
    {
        [JsonProperty("message")]
        public string Message {  get; set; }
        [JsonProperty("status")]
        public bool Status { get; set; }
        [JsonProperty("data")]
        public InitiatingResponse Data { get; set; }
    }
    public class InitiatingResponse
    {
        [JsonProperty("authorization_url")]
        public string AuthorizationUrl { get; set; }

        [JsonProperty("access_code")]
        public string AccessCode { get; set; }

        [JsonProperty("reference")]
        public string Reference { get; set; }
    }
}
