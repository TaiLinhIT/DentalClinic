using DentalClinic.Application.Common;
using DentalClinic.Application.Models;

namespace DentalClinic.Application.Abstractions;

public interface IBookingService
{
    Task<BookingLookupsDto> GetBookingLookupsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TimeSlotOptionDto>> GetAvailableSlotsAsync(Guid doctorId, Guid serviceId, DateOnly date, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentListItemDto>> GetPatientAppointmentsAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<AppointmentDetailDto?> GetAppointmentDetailAsync(Guid appointmentId, Guid? patientId = null, CancellationToken cancellationToken = default);
    Task<Result> CancelAppointmentAsync(Guid appointmentId, Guid changedByUserId, string reason, CancellationToken cancellationToken = default);
}
