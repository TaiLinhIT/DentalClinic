using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Abstractions;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result> MarkReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> SendMockAsync(Guid userId, string title, string message, NotificationType type, CancellationToken cancellationToken = default);
}
