using Biblioteka_Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka_Api.DTOs
{
    public class EgzemplarzDodaj
    {
        [Required]
        public string NumerIdentyfikacyjny { get; set; }
        
        [Required]
        public int KsiazkaId { get; set; }
    }
}
