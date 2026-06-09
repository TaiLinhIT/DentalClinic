using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class Prescription : BaseEntity
{
    public Guid TreatmentRecordId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TreatmentRecord TreatmentRecord { get; set; } = default!;
    public Patient Patient { get; set; } = default!;
    public Doctor Doctor { get; set; } = default!;
    public ICollection<PrescriptionItem> Items { get; set; } = [];
}
