using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class Room : BaseEntity
{
    public string RoomName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Appointment> Appointments { get; set; } = [];
}
