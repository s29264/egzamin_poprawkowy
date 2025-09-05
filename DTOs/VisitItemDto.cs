using System.Text.Json.Serialization;

namespace s29264_egzamin.DTOs
{
    public class VisitItemDto
    {
        [JsonPropertyName("IdVisit")]
        public int IdVisit { get; set; }

        [JsonPropertyName("Doctor")]
        public string Doctor { get; set; } = default!;

        [JsonPropertyName("Date")]
        public DateTime Date { get; set; }

        [JsonPropertyName("Price")]
        public decimal Price { get; set; }
    }
}
