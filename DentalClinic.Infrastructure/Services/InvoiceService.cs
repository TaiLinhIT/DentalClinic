using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class InvoiceService(DentalClinicDbContext dbContext) : IInvoiceService
{
    public async Task<IReadOnlyList<InvoiceListItemDto>> GetPatientInvoicesAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        var invoices = await dbContext.Invoices
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Appointment).ThenInclude(x => x.Service)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return invoices.Select(x => x.ToListItem()).ToList();
    }

    public async Task<Result> MarkPaidAsync(Guid invoiceId, PaymentMethod paymentMethod, CancellationToken cancellationToken = default)
    {
        var invoice = await dbContext.Invoices.Include(x => x.Patient).FirstOrDefaultAsync(x => x.Id == invoiceId, cancellationToken);
        if (invoice is null)
        {
            return Result.Failure("Không tìm thấy hóa đơn.");
        }

        if (invoice.Status == InvoiceStatus.Paid)
        {
            return Result.Success();
        }

        invoice.Status = InvoiceStatus.Paid;
        invoice.PaidAt = DateTime.UtcNow;
        dbContext.Payments.Add(new Payment
        {
            InvoiceId = invoice.Id,
            PaymentMethod = paymentMethod,
            Amount = invoice.FinalAmount,
            Status = PaymentStatus.Succeeded,
            TransactionCode = $"MOCK-{DateTime.UtcNow:yyyyMMddHHmmss}",
            PaidAt = DateTime.UtcNow
        });
        dbContext.Notifications.Add(new Notification
        {
            UserId = invoice.Patient.UserId,
            Title = "Thanh toán thành công",
            Message = $"Hóa đơn {invoice.Id.ToString()[..8]} đã được thanh toán bằng {paymentMethod}.",
            Type = NotificationType.Invoice,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
