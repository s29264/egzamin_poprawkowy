using System.ComponentModel.DataAnnotations;

namespace s29264_egzamin.Models
{
    public class Patient
    {
        [Key]
        public int IdPatient { get; set; }

        [Required, MaxLength(100)]
        public required string FirstName { get; set; }

        [Required, MaxLength(100)]
        public required string LastName { get; set; }

        [Required]
        public required DateOnly Birthdate { get; set; }

        public ICollection<Visit> Visits { get; set; } = new List<Visit>();

    }
}
