using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Biblioteka_Api.Models
{
    public class Egzemplarz
    {
        [Key]
        public int Id { get; set; }

        public string NumerIdentyfikacyjny { get; set; } //coś unikalnego, jakiś numer wewnętrzny np inwentaryzacyjny

        public int KsiazkaId { get; set; }


        [JsonIgnore]
        public Ksiazka? Ksiazka { get; set; }
    }
}
