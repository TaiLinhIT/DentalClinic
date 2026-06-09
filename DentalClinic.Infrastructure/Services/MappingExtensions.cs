using DentalClinic.Application.Models;
using DentalClinic.Domain.Entities;

namespace DentalClinic.Infrastructure.Services;

internal static class MappingExtensions
{
    public static AppointmentListItemDto ToListItem(this Appointment appointment)
    {
        return new AppointmentListItemDto(
            appointment.Id,
            appointment.AppointmentDate,
            appointment.StartTime,
            appointment.EndTime,
            appointment.Patient.User.FullName,
            appointment.Doctor.User.FullName,
            appointment.Service.Name,
            appointment.Room.RoomName,
            appointment.Status,
            appointment.PatientNote);
    }

    public static InvoiceListItemDto ToListItem(this Invoice invoice)
    {
        return new InvoiceListItemDto(
            invoice.Id,
            invoice.Patient.User.FullName,
            invoice.Appointment.Service.Name,
            invoice.FinalAmount,
            invoice.Status,
            invoice.CreatedAt,
            invoice.PaidAt);
    }
}
