using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class TreatmentRecord : BaseEntity
{
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentDescription { get; set; } = string.Empty;
    public string? DoctorNote { get; set; }
    public DateOnly? FollowUpDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Appointment Appointment { get; set; } = default!;
    public Patient Patient { get; set; } = default!;
    public Doctor Doctor { get; set; } = default!;
    public Prescription? Prescription { get; set; }
}
