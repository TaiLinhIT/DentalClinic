using DentalClinic.Application.Common;
using DentalClinic.Application.Models;

namespace DentalClinic.Application.Abstractions;

public interface IDoctorService
{
    Task<DoctorDashboardDto> GetDashboardAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentListItemDto>> GetTodayAppointmentsAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<PatientClinicalProfileDto?> GetPatientDetailAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> AddTreatmentRecordAsync(TreatmentRecordRequest request, CancellationToken cancellationToken = default);
    Task<Result<Guid>> AddPrescriptionAsync(PrescriptionRequest request, CancellationToken cancellationToken = default);
    Task<Result> CompleteAppointmentAsync(Guid appointmentId, Guid doctorId, Guid changedByUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorScheduleDto>> GetScheduleAsync(Guid doctorId, CancellationToken cancellationToken = default);
}
