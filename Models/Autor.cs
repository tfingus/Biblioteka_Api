using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_Api.Models
{
    public class Autor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Imie { get; set; }

        [Required]
        public string Nazwisko { get; set; }

        [JsonIgnore]
        public ICollection<Ksiazka> Ksiazki { get; set; } = new List<Ksiazka>();

    }
}
