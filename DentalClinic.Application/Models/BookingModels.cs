using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Models;

public sealed record ServiceOptionDto(
    Guid Id,
    string Name,
    string Description,
    int DurationMinutes,
    decimal Price,
    string? IconUrl);

public sealed record DoctorOptionDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Specialty,
    string Bio,
    int YearsOfExperience,
    decimal ConsultationFee,
    string? AvatarUrl);

public sealed record RoomOptionDto(Guid Id, string RoomName, string Description);

public sealed record BookingLookupsDto(
    IReadOnlyList<ServiceOptionDto> Services,
    IReadOnlyList<DoctorOptionDto> Doctors);

public sealed record TimeSlotOptionDto(TimeOnly StartTime, TimeOnly EndTime, string Label);

public sealed class CreateAppointmentRequest
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid ServiceId { get; set; }
    public Guid? RoomId { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public string? PatientNote { get; set; }
    public Guid CreatedByUserId { get; set; }
}

public sealed record AppointmentListItemDto(
    Guid Id,
    DateOnly AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string PatientName,
    string DoctorName,
    string ServiceName,
    string RoomName,
    AppointmentStatus Status,
    string? PatientNote);

public sealed record AppointmentStatusHistoryDto(
    AppointmentStatus? OldStatus,
    AppointmentStatus NewStatus,
    string ChangedBy,
    DateTime ChangedAt,
    string? Note);

public sealed record InvoiceSummaryDto(
    Guid Id,
    decimal TotalAmount,
    decimal DiscountAmount,
    decimal FinalAmount,
    InvoiceStatus Status,
    DateTime CreatedAt,
    DateTime? PaidAt);

public sealed record TreatmentSummaryDto(
    Guid Id,
    string Diagnosis,
    string TreatmentDescription,
    string? DoctorNote,
    DateOnly? FollowUpDate,
    DateTime CreatedAt);

public sealed record PrescriptionItemDto(
    string MedicineName,
    string Dosage,
    string Frequency,
    string Duration,
    string? Instruction);

public sealed record PrescriptionSummaryDto(
    Guid Id,
    string? Note,
    DateTime CreatedAt,
    IReadOnlyList<PrescriptionItemDto> Items);

public sealed class AppointmentDetailDto
{
    public Guid Id { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; }
    public string? PatientNote { get; set; }
    public string? CancelReason { get; set; }
    public InvoiceSummaryDto? Invoice { get; set; }
    public TreatmentSummaryDto? Treatment { get; set; }
    public PrescriptionSummaryDto? Prescription { get; set; }
    public IReadOnlyList<AppointmentStatusHistoryDto> History { get; set; } = [];
}
