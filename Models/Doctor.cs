using System.ComponentModel.DataAnnotations;

namespace s29264_egzamin.Models
{
    public class Doctor
    {
        [Key]
        public int IdDoctor { get; set; }

        [Required, MaxLength(100)]
        public required string FirstName { get; set; }

        [Required, MaxLength(100)]
        public required string LastName { get; set; }

        [MaxLength(100)]
        public string? Specialization {  get; set; }

        [Required]
        public decimal PricePerVisit { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public ICollection<Visit> Visits { get; set; } = new List<Visit>();

        public string FullName => $"{FirstName} {LastName}";
    }
}
