using System.Text.Json.Serialization;

namespace Quran.Models.Entities
{
    public class Reciter
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
    public class Reciters
    {

        [JsonPropertyName("reciters")]
        public List<Reciter> ListOfReciters { get; set; } =[];
    }
}
