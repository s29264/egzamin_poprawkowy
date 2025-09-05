using System.ComponentModel.DataAnnotations;

namespace s29264_egzamin.Models
{
    public class Visit
    {
        public int IdVisit { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}
