using Microsoft.EntityFrameworkCore;
using s29264_egzamin.Data;
using s29264_egzamin.Models;
using s29264_egzamin.Repositories.Interfaces;

namespace s29264_egzamin.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;
        public PatientRepository(AppDbContext context) => _context = context;

        public Task<Patient?> GetByIdAsync(int id, CancellationToken ct = default)
            => _context.Patients.FirstOrDefaultAsync(p => p.IdPatient == id, ct);

        public Task<Patient?> GetByIdWithVisitsAsync(int id, CancellationToken ct = default)
            => _context.Patients
                .Include(p => p.Visits)
                    .ThenInclude(v => v.Doctor)
                .FirstOrDefaultAsync(p => p.IdPatient == id, ct);
    }
}
