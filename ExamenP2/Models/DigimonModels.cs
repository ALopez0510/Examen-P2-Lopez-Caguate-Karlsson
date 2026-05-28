using System.Collections.Generic;
using Newtonsoft.Json;

namespace ExamenP2.Models
{
    public class DigimonDetail
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("types")]
        public List<DigimonType> Types { get; set; }
    }

    public class DigimonType
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}