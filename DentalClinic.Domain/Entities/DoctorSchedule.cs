using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class DoctorSchedule : BaseEntity
{
    public Guid DoctorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotDurationMinutes { get; set; } = 30;
    public bool IsActive { get; set; } = true;

    public Doctor Doctor { get; set; } = default!;
}
