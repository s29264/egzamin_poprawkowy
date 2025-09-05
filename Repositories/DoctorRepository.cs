using Microsoft.EntityFrameworkCore;
using s29264_egzamin.Data;
using s29264_egzamin.Models;
using s29264_egzamin.Repositories.Interfaces;


namespace s29264_egzamin.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _context;
        public DoctorRepository(AppDbContext context) => _context = context;

        public Task<Doctor?> GetByIdAsync(int id, CancellationToken ct = default)
            => _context.Doctors.FirstOrDefaultAsync(d => d.IdDoctor == id, ct);

        public Task<List<Schedule>> GetSchedulesForDayAsync(int IdDoctor, DayOfWeek day, CancellationToken ct = default)
            => _context.Schedules
                .Where(s => s.IdDoctor == IdDoctor && s.DayOfWeek == day)
                .ToListAsync(ct);
    }
}
