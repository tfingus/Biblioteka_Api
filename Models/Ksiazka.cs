using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_Api.Models
{
    public class Ksiazka
    {
        [Key]
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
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

        [JsonIgnore]
        public Autor? Autor { get; set; }

        [JsonIgnore]
        public ICollection<Egzemplarz> Egzemplarze { get; set; } = new List<Egzemplarz>();

    }
}
