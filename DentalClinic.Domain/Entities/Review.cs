using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class Review : BaseEntity
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid AppointmentId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient Patient { get; set; } = default!;
    public Doctor Doctor { get; set; } = default!;
    public Appointment Appointment { get; set; } = default!;
}
