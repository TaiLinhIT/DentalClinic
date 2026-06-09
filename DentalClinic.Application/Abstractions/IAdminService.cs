using DentalClinic.Application.Common;
using DentalClinic.Application.Models;

namespace DentalClinic.Application.Abstractions;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateDoctorAsync(CreateDoctorRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorOptionDto>> GetDoctorsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceOptionDto>> GetServicesAsync(bool includeInactive = true, CancellationToken cancellationToken = default);
    Task<Result<Guid>> SaveServiceAsync(ServiceEditDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoomOptionDto>> GetRoomsAsync(bool includeInactive = true, CancellationToken cancellationToken = default);
    Task<Result<Guid>> SaveRoomAsync(RoomEditDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorScheduleDto>> GetSchedulesAsync(CancellationToken cancellationToken = default);
    Task<Result<Guid>> SaveScheduleAsync(DoctorScheduleEditDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentListItemDto>> GetAppointmentsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KeyValuePair<string, string>>> GetSettingsAsync(CancellationToken cancellationToken = default);
}
