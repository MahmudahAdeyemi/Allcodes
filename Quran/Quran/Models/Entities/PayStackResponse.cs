using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class PaystackResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; }
        [JsonPropertyName("data")]
        public PaystackData Data { get; set; }
    }
    public class PaystackCustomer
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }
    }

    public class PaystackData
    {
        [JsonPropertyName("amount")]
        public int Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }
        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("reference")]
        public string Reference { get; set; }
        [JsonPropertyName("customer")]
        public PaystackCustomer Customer { get; set; }
    }

}
