using DentalClinic.Domain.Enums;

namespace DentalClinic.Application.Models;

public sealed record AuthenticatedUserDto(
    Guid UserId,
    string FullName,
    string Email,
    UserRole Role,
    Guid? PatientId,
    Guid? DoctorId);

public sealed record LoginRequest(string Email, string Password);

public sealed record RegisterPatientRequest(
    string FullName,
    string Email,
    string Password,
    string? PhoneNumber);

public sealed class PatientProfileRequest
{
    public Guid PatientId { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; } = Gender.Unknown;
    public string? Address { get; set; }
    public string? AllergyNote { get; set; }
    public string? MedicalHistory { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
}
