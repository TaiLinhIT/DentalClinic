using DentalClinic.Domain.Common;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Domain.Entities;

public class Patient : BaseEntity
{
    public Guid UserId { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; } = Gender.Unknown;
    public string? Address { get; set; }
    public string? AllergyNote { get; set; }
    public string? MedicalHistory { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }

    public AppUser User { get; set; } = default!;
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<TreatmentRecord> TreatmentRecords { get; set; } = [];
    public ICollection<Prescription> Prescriptions { get; set; } = [];
    public ICollection<Invoice> Invoices { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
