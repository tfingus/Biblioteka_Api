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
        public string Tytul { get; set; }
        
        [Range(0, 3000)]
        public int Rok { get; set; }
        
        [Required]
        public int AutorId { get; set; }

        [JsonIgnore]
        public Autor? Autor { get; set; }

        [JsonIgnore]
        public ICollection<Egzemplarz> Egzemplarze { get; set; } = new List<Egzemplarz>();

    }
}
