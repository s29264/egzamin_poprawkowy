using System.Text.Json.Serialization;

namespace s29264_egzamin.DTOs
{
    public class PatientDetailsDto
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; } = default!;

        [JsonPropertyName("lastName")]
        public string LastName { get; set; } = default!;

        [JsonPropertyName("birthdate")]
        public DateOnly Birthdate { get; set; }

        [JsonPropertyName("totalAmountMoneySpent")]
        public decimal TotalAmountMoneySpent { get; set; }

        [JsonPropertyName("numberOfVisit")]
        public int NumberOfVisit { get; set; }

        [JsonPropertyName("visits")]
        public List<VisitItemDto> Visits { get; set; } = new();
    }
}
