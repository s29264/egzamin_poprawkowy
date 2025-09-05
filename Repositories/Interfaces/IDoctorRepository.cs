using s29264_egzamin.Models;

namespace s29264_egzamin.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task<Doctor?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<Schedule>> GetSchedulesForDayAsync(int doctorId, DayOfWeek day, CancellationToken ct = default);
    }
}
