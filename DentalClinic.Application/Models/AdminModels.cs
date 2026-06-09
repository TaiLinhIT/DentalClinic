using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Models;

public sealed record UserListItemDto(Guid Id, string FullName, string Email, string? PhoneNumber, UserRole Role, bool IsActive);

public sealed class CreateDoctorRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = "Password123!";
    public string? PhoneNumber { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public decimal ConsultationFee { get; set; }
}

public sealed class ServiceEditDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public decimal Price { get; set; }
    public string? IconUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class RoomEditDto
{
    public Guid? Id { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed record DoctorScheduleDto(
    Guid Id,
    Guid DoctorId,
    string DoctorName,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int SlotDurationMinutes,
    bool IsActive);

public sealed class DoctorScheduleEditDto
{
    public Guid? Id { get; set; }
    public Guid DoctorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
    public TimeOnly StartTime { get; set; } = new(8, 0);
    public TimeOnly EndTime { get; set; } = new(17, 0);
    public int SlotDurationMinutes { get; set; } = 30;
    public bool IsActive { get; set; } = true;
}
