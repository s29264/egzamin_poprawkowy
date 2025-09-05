using Microsoft.EntityFrameworkCore;
using s29264_egzamin.Data;
using s29264_egzamin.Models;
using s29264_egzamin.Repositories.Interfaces;

namespace s29264_egzamin.Repositories
{
    public class VisitRepository : IVisitRepository
    {
        private readonly AppDbContext _context;
        public VisitRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Visit visit, CancellationToken ct = default)
        {
            await _context.Visits.AddAsync(visit, ct);
        }

        public Task SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);

        public Task<bool> PatientHasFutureVisitAsync(int patientId, DateTime nowUtc, CancellationToken ct = default)
            => _context.Visits.AnyAsync(v => v.PatientId == patientId && v.Date > nowUtc, ct);
    }
}
