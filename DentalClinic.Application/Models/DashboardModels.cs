using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Models;

public sealed record DashboardMetricDto(string Label, decimal Value, string Suffix = "", string Tone = "blue");

public sealed record PatientDashboardDto(
    string PatientName,
    int UpcomingAppointments,
    int CompletedAppointments,
    int UnreadNotifications,
    decimal OpenInvoiceAmount,
    IReadOnlyList<AppointmentListItemDto> Upcoming);

public sealed record DoctorDashboardDto(
    string DoctorName,
    int TodayAppointments,
    int CheckedIn,
    int CompletedToday,
    decimal TodayRevenue,
    IReadOnlyList<AppointmentListItemDto> TodaySchedule);

public sealed record ReceptionDashboardDto(
    int TodayAppointments,
    int Waiting,
    int InProgress,
    int Completed,
    IReadOnlyList<AppointmentListItemDto> TodaySchedule);

public sealed record AdminDashboardDto(
    int Users,
    int Doctors,
    int ActiveServices,
    int Rooms,
    int AppointmentsThisMonth,
    decimal RevenueThisMonth,
    decimal CancellationRate);

public sealed record ReportDashboardDto(
    int TotalAppointments,
    int CompletedAppointments,
    int CancelledAppointments,
    decimal Revenue,
    decimal CancellationRate,
    IReadOnlyList<DashboardMetricDto> Metrics,
    IReadOnlyList<AppointmentStatusCountDto> StatusBreakdown);

public sealed record AppointmentStatusCountDto(AppointmentStatus Status, int Count);
