using s29264_egzamin.Models;

namespace s29264_egzamin.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<Patient?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<Patient?> GetByIdWithVisitsAsync(int id, CancellationToken ct = default);
    }
}
