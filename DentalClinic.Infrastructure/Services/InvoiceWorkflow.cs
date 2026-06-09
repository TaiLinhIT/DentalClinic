using DentalClinic.Application.Common;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class InvoiceWorkflow(DentalClinicDbContext dbContext)
{
    public async Task<Result<Guid>> CreateForAppointmentAsync(Guid appointmentId, CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.Invoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AppointmentId == appointmentId, cancellationToken);

        if (existing is not null)
        {
            return Result<Guid>.Success(existing.Id);
        }

        var appointment = await dbContext.Appointments
            .Include(x => x.Patient)
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Include(x => x.Service)
            .FirstOrDefaultAsync(x => x.Id == appointmentId, cancellationToken);

        if (appointment is null)
        {
            return Result<Guid>.Failure("Không tìm thấy lịch hẹn.");
        }

        var total = appointment.Service.Price + appointment.Doctor.ConsultationFee;
        var invoice = new Invoice
        {
            AppointmentId = appointment.Id,
            PatientId = appointment.PatientId,
            TotalAmount = total,
            DiscountAmount = 0,
            FinalAmount = total,
            Status = InvoiceStatus.Issued,
            CreatedAt = DateTime.UtcNow,
            Items =
            [
                new InvoiceItem
                {
                    ItemName = appointment.Service.Name,
                    Quantity = 1,
                    UnitPrice = appointment.Service.Price,
                    TotalPrice = appointment.Service.Price
                },
                new InvoiceItem
                {
                    ItemName = $"Phí tư vấn {appointment.Doctor.User.FullName}",
                    Quantity = 1,
                    UnitPrice = appointment.Doctor.ConsultationFee,
                    TotalPrice = appointment.Doctor.ConsultationFee
                }
            ]
        };

        dbContext.Invoices.Add(invoice);
        dbContext.Notifications.Add(new Notification
        {
            UserId = appointment.Patient.UserId,
            Title = "Hóa đơn mới",
            Message = $"Hóa đơn cho lịch hẹn {appointment.AppointmentDate:dd/MM/yyyy} có tổng thanh toán {invoice.FinalAmount:n0} VND.",
            Type = NotificationType.Invoice,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(invoice.Id);
    }
}
