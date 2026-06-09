namespace DentalClinic.Application.Models;

public sealed class TreatmentRecordRequest
{
    public Guid AppointmentId { get; set; }
    public Guid DoctorId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentDescription { get; set; } = string.Empty;
    public string? DoctorNote { get; set; }
    public DateOnly? FollowUpDate { get; set; }
}

public sealed class PrescriptionRequest
{
    public Guid TreatmentRecordId { get; set; }
    public Guid DoctorId { get; set; }
    public string? Note { get; set; }
    public List<PrescriptionItemDto> Items { get; set; } = [];
}

public sealed record PatientClinicalProfileDto(
    Guid PatientId,
    string FullName,
    string Email,
    string? PhoneNumber,
    DateOnly? DateOfBirth,
    string Gender,
    string? Address,
    string? AllergyNote,
    string? MedicalHistory,
    IReadOnlyList<TreatmentSummaryDto> Treatments,
    IReadOnlyList<PrescriptionSummaryDto> Prescriptions);
