using System.ComponentModel.DataAnnotations;

namespace s29264_egzamin.DTOs
{
    public class CreateVisitDto
    {
        [Required]
        public int IdPatient { get; set; }

        [Required]
        public int IdDoctor { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
