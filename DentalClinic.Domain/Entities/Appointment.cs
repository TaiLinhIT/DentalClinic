using DentalClinic.Domain.Common;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Domain.Entities;

public class Appointment : BaseEntity
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid ServiceId { get; set; }
    public Guid RoomId { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string? PatientNote { get; set; }
    public string? CancelReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient Patient { get; set; } = default!;
    public Doctor Doctor { get; set; } = default!;
    public Service Service { get; set; } = default!;
    public Room Room { get; set; } = default!;
    public ICollection<AppointmentStatusHistory> StatusHistory { get; set; } = [];
    public TreatmentRecord? TreatmentRecord { get; set; }
    public Invoice? Invoice { get; set; }
    public Review? Review { get; set; }
}
