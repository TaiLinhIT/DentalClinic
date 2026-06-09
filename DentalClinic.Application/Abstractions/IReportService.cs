using DentalClinic.Application.Models;

namespace DentalClinic.Application.Abstractions;

public interface IReportService
{
    Task<ReportDashboardDto> GetReportsAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default);
}
