using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class ReportService(DentalClinicDbContext dbContext) : IReportService
{
    public async Task<ReportDashboardDto> GetReportsAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? today.AddDays(1);

        var query = dbContext.Appointments
            .AsNoTracking()
            .Where(x => x.AppointmentDate >= start && x.AppointmentDate <= end);

        var total = await query.CountAsync(cancellationToken);
        var completed = await query.CountAsync(x => x.Status == AppointmentStatus.Completed, cancellationToken);
        var cancelled = await query.CountAsync(x => x.Status == AppointmentStatus.Cancelled, cancellationToken);
        var revenue = await dbContext.Invoices
            .AsNoTracking()
            .Where(x => x.CreatedAt.Date >= start.ToDateTime(TimeOnly.MinValue).Date && x.CreatedAt.Date <= end.ToDateTime(TimeOnly.MinValue).Date && x.Status == InvoiceStatus.Paid)
            .SumAsync(x => (decimal?)x.FinalAmount, cancellationToken) ?? 0m;

        var grouped = await query
            .GroupBy(x => x.Status)
            .Select(x => new AppointmentStatusCountDto(x.Key, x.Count()))
            .ToListAsync(cancellationToken);

        var cancellationRate = total == 0 ? 0 : Math.Round(cancelled * 100m / total, 1);
        var metrics = new List<DashboardMetricDto>
        {
            new("Lịch hẹn", total, "", "blue"),
            new("Hoàn tất", completed, "", "green"),
            new("Doanh thu", revenue, " VND", "cyan"),
            new("Tỷ lệ hủy", cancellationRate, "%", "red")
        };

        return new ReportDashboardDto(total, completed, cancelled, revenue, cancellationRate, metrics, grouped);
    }
}
