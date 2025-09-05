using s29264_egzamin.DTOs;
using s29264_egzamin.Repositories.Interfaces;
using s29264_egzamin.Exceptions;

namespace s29264_egzamin.Services
{
    public class PatientService : Interfaces.IPatientService
    {
        private readonly IPatientRepository _patients;

        public PatientService(IPatientRepository patients)
        {
            _patients = patients;
        }

        public async Task<PatientDetailsDto> GetPatientDetailsAsync(int IdPatient, CancellationToken ct = default)
        {
            var patient = await _patients.GetByIdWithVisitsAsync(IdPatient, ct);
            if (patient == null)
                throw new NotFoundException($"Patient with id {IdPatient} not found.");

            var visits = patient.Visits
                .OrderBy(v => v.Date)
                .Select(v => new VisitItemDto
                {
                    IdVisit = v.IdVisit,
                    Doctor = v.Doctor.FullName,
                    Date = v.Date,
                    Price = v.Price
                })
                .ToList();

            var dto = new PatientDetailsDto
            {
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Birthdate = patient.Birthdate,
                NumberOfVisit = visits.Count,
                TotalAmountMoneySpent = visits.Sum(v => v.Price),
                Visits = visits
            };

            return dto;
        }
    }
}
