using s29264_egzamin.DTOs;
using s29264_egzamin.Models;
using s29264_egzamin.Repositories.Interfaces;
using s29264_egzamin.Exceptions;

namespace s29264_egzamin.Services
{
    public class VisitService : Interfaces.IVisitService
    {
        private readonly IPatientRepository _patients;
        private readonly IDoctorRepository _doctors;
        private readonly IVisitRepository _visits;
        private readonly IScheduleRepository _schedules;

        public VisitService(IPatientRepository patients, IDoctorRepository doctors, IVisitRepository visits, IScheduleRepository schedules)
        {
            _patients = patients;
            _doctors = doctors;
            _visits = visits;
            _schedules = schedules;
        }

        public async Task<int> CreateVisitAsync(CreateVisitDto dto, CancellationToken ct = default)
        {
            var patient = await _patients.GetByIdAsync(dto.IdPatient, ct);
            if (patient == null)
                throw new NotFoundException($"Patient with id {dto.IdPatient} not found.");

            var doctor = await _doctors.GetByIdAsync(dto.IdDoctor, ct);
            if (doctor == null)
                throw new NotFoundException($"Doctor with id {dto.IdDoctor} not found.");

            var now = DateTime.UtcNow;
            if (await _visits.PatientHasFutureVisitAsync(patient.IdPatient, now, ct))
                throw new ConflictException("Patient already has a scheduled future visit.");

            var targetLocal = dto.Date;
            var schedules = await _schedules.GetSchedulesForDayAsync(doctor.IdDoctor, targetLocal.DayOfWeek, ct);
            var time = targetLocal.TimeOfDay;
            var worksNow = schedules.Any(s => time >= s.DateFrom && time <= s.DateTo);
            if (!worksNow)
                throw new ConflictException("Doctor is not available at the selected date/time (outside working hours).");

            var visit = new Visit
            {
                PatientId = patient.IdPatient,
                DoctorId = doctor.IdDoctor,
                Date = targetLocal,
                Price = doctor.PricePerVisit
            };

            await _visits.AddAsync(visit, ct);
            await _visits.SaveChangesAsync(ct);

            return visit.IdVisit;
        }
    }
}
