using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Models;

public sealed record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    NotificationType Type,
    bool IsRead,
    DateTime CreatedAt);

public sealed record InvoiceListItemDto(
    Guid Id,
    string PatientName,
    string ServiceName,
    decimal FinalAmount,
    InvoiceStatus Status,
    DateTime CreatedAt,
    DateTime? PaidAt);
