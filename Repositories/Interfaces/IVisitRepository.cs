using s29264_egzamin.Models;

namespace s29264_egzamin.Repositories.Interfaces
{
    public interface IVisitRepository
    {
        Task AddAsync(Visit visit, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
        Task<bool> PatientHasFutureVisitAsync(int patientId, DateTime nowUtc, CancellationToken ct = default);
    }
}
