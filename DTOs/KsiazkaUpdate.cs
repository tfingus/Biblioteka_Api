using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_Api.DTOs
{
    public class KsiazkaUpdate
    {
        [Required]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [JsonPropertyName("title")]
        public string Tytul { get; set; }

        [Required]
        [JsonPropertyName("year")]
        public int Rok { get; set; }

        [Required]
        [JsonPropertyName("author")]
        public int AutorId { get; set; }
    }
}
