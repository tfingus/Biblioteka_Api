using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_Api.DTOs
{
    public class AutorUpdate
    {
        [Required]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [JsonPropertyName("first_name")]
        public string Imie { get; set; }

        [Required]
        [JsonPropertyName("last_name")]
        public string Nazwisko { get; set; }
    }
}
