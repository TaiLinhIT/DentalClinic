using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class Doctor : BaseEntity
{
    public Guid UserId { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public decimal ConsultationFee { get; set; }
    public bool IsAvailable { get; set; } = true;

    public AppUser User { get; set; } = default!;
    public ICollection<DoctorSchedule> Schedules { get; set; } = [];
    public ICollection<DoctorTimeOff> TimeOffs { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<TreatmentRecord> TreatmentRecords { get; set; } = [];
    public ICollection<Prescription> Prescriptions { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
