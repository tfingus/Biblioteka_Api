using Biblioteka_Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka_Api.DTOs
{
    public class EgzemplarzOdczyt
    {
        public int Id { get; set; }

        public string NumerIdentyfikacyjny { get; set; }

        public int KsiazkaId { get; set; }
    }
}
