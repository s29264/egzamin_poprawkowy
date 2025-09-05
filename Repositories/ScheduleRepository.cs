using Microsoft.EntityFrameworkCore;
using s29264_egzamin.Data;
using s29264_egzamin.Models;
using s29264_egzamin.Repositories.Interfaces;

namespace s29264_egzamin.Repositories
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly AppDbContext _context;
        public ScheduleRepository(AppDbContext context) => _context = context;

        public Task<List<Schedule>> GetSchedulesForDayAsync(int doctorId, DayOfWeek day, CancellationToken ct = default)
            => _context.Schedules.Where(s => s.IdDoctor == doctorId && s.DayOfWeek == day).ToListAsync(ct);
    }
}
