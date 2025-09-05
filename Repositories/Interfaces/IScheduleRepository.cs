using s29264_egzamin.Models;

namespace s29264_egzamin.Repositories.Interfaces
{
    public interface IScheduleRepository
    {
        Task<List<Schedule>> GetSchedulesForDayAsync(int doctorId, DayOfWeek day, CancellationToken ct = default);
    }
}
