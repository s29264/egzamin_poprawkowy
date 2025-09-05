using s29264_egzamin.DTOs;

namespace s29264_egzamin.Services.Interfaces
{
    public interface IPatientService
    {
        Task<PatientDetailsDto> GetPatientDetailsAsync(int patientId, CancellationToken ct = default);
    }
}
