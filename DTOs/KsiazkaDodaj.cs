using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_Api.DTOs
{
    public class KsiazkaDodaj
    {
        [Required]
        [JsonPropertyName("title")]
        public string Tytul { get; set; }

        [Required]
        [Range(0, 3000)]
        [JsonPropertyName("year")]
        public int Rok { get; set; }    

        [Required]
        [JsonPropertyName("authorId")]
        public int AutorId { get; set; }
    }
}
