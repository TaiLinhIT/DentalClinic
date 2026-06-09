using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class ReceptionService(DentalClinicDbContext dbContext, InvoiceWorkflow invoiceWorkflow) : IReceptionService
{
    public async Task<ReceptionDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var appointments = await GetAppointmentsByDateAsync(today, cancellationToken);

        return new ReceptionDashboardDto(
            appointments.Count,
            appointments.Count(x => x.Status is AppointmentStatus.Pending or AppointmentStatus.Confirmed or AppointmentStatus.CheckedIn),
            appointments.Count(x => x.Status == AppointmentStatus.InProgress),
            appointments.Count(x => x.Status == AppointmentStatus.Completed),
            appointments);
    }

    public async Task<IReadOnlyList<AppointmentListItemDto>> GetAppointmentsByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var appointments = await dbContext.Appointments
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Include(x => x.Service)
            .Include(x => x.Room)
            .Where(x => x.AppointmentDate == date)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(x => x.ToListItem()).ToList();
    }

    public async Task<IReadOnlyList<UserListItemDto>> GetPatientsAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Patients
            .AsNoTracking()
            .Include(x => x.User)
            .OrderBy(x => x.User.FullName)
            .Select(x => new UserListItemDto(x.Id, x.User.FullName, x.User.Email, x.User.PhoneNumber, x.User.Role, x.User.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result> ChangeAppointmentStatusAsync(Guid appointmentId, AppointmentStatus newStatus, Guid changedByUserId, string? note = null, CancellationToken cancellationToken = default)
    {
        var appointment = await dbContext.Appointments.Include(x => x.Patient).FirstOrDefaultAsync(x => x.Id == appointmentId, cancellationToken);
        if (appointment is null)
        {
            return Result.Failure("Không tìm thấy lịch hẹn.");
        }

        if (appointment.Status == newStatus)
        {
            return Result.Success();
        }

        var oldStatus = appointment.Status;
        appointment.Status = newStatus;
        dbContext.AppointmentStatusHistory.Add(new()
        {
            AppointmentId = appointment.Id,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Note = note
        });

        dbContext.Notifications.Add(new()
        {
            UserId = appointment.Patient.UserId,
            Title = "Cập nhật trạng thái lịch hẹn",
            Message = $"Lịch hẹn ngày {appointment.AppointmentDate:dd/MM/yyyy} lúc {appointment.StartTime:HH\\:mm} chuyển sang {newStatus}.",
            Type = NotificationType.Appointment,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public Task<Result<Guid>> CreateInvoiceAsync(Guid appointmentId, CancellationToken cancellationToken = default)
    {
        return invoiceWorkflow.CreateForAppointmentAsync(appointmentId, cancellationToken);
    }

    public async Task<IReadOnlyList<InvoiceListItemDto>> GetInvoicesAsync(CancellationToken cancellationToken = default)
    {
        var invoices = await dbContext.Invoices
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Appointment).ThenInclude(x => x.Service)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return invoices.Select(x => x.ToListItem()).ToList();
    }
}
