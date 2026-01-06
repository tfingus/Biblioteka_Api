using System.Text.Json.Serialization;

namespace Biblioteka_Api.DTOs
{
    public class AutorOdczyt
    {
        [JsonPropertyName("id")]

        public int Id { get; set; }

        [JsonPropertyName("first_name")]
        public string Imie { get; set; }

        [JsonPropertyName("last_name")]
        public string Nazwisko { get; set; }
    }
}
