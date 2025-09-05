namespace s29264_egzamin.Models
{
    public class Schedule
    {
        public int IdSchedule { get; set; }

        public int IdDoctor { get; set; }
        public required Doctor Doctor { get; set; }

        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan DateFrom { get; set; }
        public TimeSpan DateTo { get; set; }
    }
}
