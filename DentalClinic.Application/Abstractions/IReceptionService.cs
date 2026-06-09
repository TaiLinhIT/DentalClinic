using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Abstractions;

public interface IReceptionService
{
    Task<ReceptionDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentListItemDto>> GetAppointmentsByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserListItemDto>> GetPatientsAsync(CancellationToken cancellationToken = default);
    Task<Result> ChangeAppointmentStatusAsync(Guid appointmentId, AppointmentStatus newStatus, Guid changedByUserId, string? note = null, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateInvoiceAsync(Guid appointmentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InvoiceListItemDto>> GetInvoicesAsync(CancellationToken cancellationToken = default);
}
