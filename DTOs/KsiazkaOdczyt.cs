using System.Text.Json.Serialization;

namespace Biblioteka_Api.DTOs
{
    public class KsiazkaOdczyt
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Tytul { get; set; }

        [JsonPropertyName("year")]
        public int Rok { get; set; }

        [JsonPropertyName("author")]
        public AutorOdczyt Autor { get; set; }
    }
}
