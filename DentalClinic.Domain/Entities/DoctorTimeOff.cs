using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class DoctorTimeOff : BaseEntity
{
    public Guid DoctorId { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string? Reason { get; set; }

    public Doctor Doctor { get; set; } = default!;
}
