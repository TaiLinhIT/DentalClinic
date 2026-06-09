using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Abstractions;

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceListItemDto>> GetPatientInvoicesAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<Result> MarkPaidAsync(Guid invoiceId, PaymentMethod paymentMethod, CancellationToken cancellationToken = default);
}
