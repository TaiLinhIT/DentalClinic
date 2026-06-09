using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class BookingService(DentalClinicDbContext dbContext) : IBookingService
{
    private static readonly AppointmentStatus[] BlockingStatuses =
    [
        AppointmentStatus.Pending,
        AppointmentStatus.Confirmed,
        AppointmentStatus.CheckedIn,
        AppointmentStatus.InProgress,
        AppointmentStatus.Completed
    ];

    public async Task<BookingLookupsDto> GetBookingLookupsAsync(CancellationToken cancellationToken = default)
    {
        var services = await dbContext.Services
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new ServiceOptionDto(x.Id, x.Name, x.Description ?? "", x.DurationMinutes, x.Price, x.IconUrl))
            .ToListAsync(cancellationToken);

        var doctors = await dbContext.Doctors
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.IsAvailable && x.User.IsActive)
            .OrderBy(x => x.User.FullName)
            .Select(x => new DoctorOptionDto(x.Id, x.UserId, x.User.FullName, x.Specialty, x.Bio ?? "", x.YearsOfExperience, x.ConsultationFee, x.User.AvatarUrl))
            .ToListAsync(cancellationToken);

        return new BookingLookupsDto(services, doctors);
    }

    public async Task<IReadOnlyList<TimeSlotOptionDto>> GetAvailableSlotsAsync(Guid doctorId, Guid serviceId, DateOnly date, CancellationToken cancellationToken = default)
    {
        if (date < DateOnly.FromDateTime(DateTime.Today))
        {
            return [];
        }

        var service = await dbContext.Services.AsNoTracking().FirstOrDefaultAsync(x => x.Id == serviceId && x.IsActive, cancellationToken);
        if (service is null)
        {
            return [];
        }

        var schedules = await dbContext.DoctorSchedules
            .AsNoTracking()
            .Where(x => x.DoctorId == doctorId && x.DayOfWeek == date.DayOfWeek && x.IsActive)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        if (schedules.Count == 0)
        {
            return [];
        }

        var appointments = await dbContext.Appointments
            .AsNoTracking()
            .Where(x => x.DoctorId == doctorId && x.AppointmentDate == date && BlockingStatuses.Contains(x.Status))
            .Select(x => new { x.StartTime, x.EndTime })
            .ToListAsync(cancellationToken);

        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = date.ToDateTime(TimeOnly.MaxValue);
        var timeOffs = await dbContext.DoctorTimeOffs
            .AsNoTracking()
            .Where(x => x.DoctorId == doctorId && x.StartDateTime <= dayEnd && dayStart <= x.EndDateTime)
            .Select(x => new { x.StartDateTime, x.EndDateTime })
            .ToListAsync(cancellationToken);

        var slots = new List<TimeSlotOptionDto>();
        foreach (var schedule in schedules)
        {
            var cursor = schedule.StartTime;
            var step = TimeSpan.FromMinutes(schedule.SlotDurationMinutes);
            var duration = TimeSpan.FromMinutes(service.DurationMinutes);

            while (cursor.Add(duration) <= schedule.EndTime)
            {
                var end = cursor.Add(duration);
                var blockedByAppointment = appointments.Any(x => Overlaps(cursor, end, x.StartTime, x.EndTime));
                var blockedByTimeOff = timeOffs.Any(x => Overlaps(date.ToDateTime(cursor), date.ToDateTime(end), x.StartDateTime, x.EndDateTime));

                if (!blockedByAppointment && !blockedByTimeOff)
                {
                    slots.Add(new TimeSlotOptionDto(cursor, end, $"{cursor:HH\\:mm} - {end:HH\\:mm}"));
                }

                cursor = cursor.Add(step);
            }
        }

        return slots;
    }

    public async Task<Result<Guid>> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var patient = await dbContext.Patients.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == request.PatientId, cancellationToken);
        if (patient is null)
        {
            return Result<Guid>.Failure("Không tìm thấy bệnh nhân.");
        }

        var service = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == request.ServiceId && x.IsActive, cancellationToken);
        if (service is null)
        {
            return Result<Guid>.Failure("Dịch vụ không khả dụng.");
        }

        var endTime = request.StartTime.Add(TimeSpan.FromMinutes(service.DurationMinutes));
        var slots = await GetAvailableSlotsAsync(request.DoctorId, request.ServiceId, request.AppointmentDate, cancellationToken);
        if (!slots.Any(x => x.StartTime == request.StartTime && x.EndTime == endTime))
        {
            return Result<Guid>.Failure("Khung giờ này không còn trống.");
        }

        var roomResult = await ResolveRoomAsync(request.RoomId, request.AppointmentDate, request.StartTime, endTime, cancellationToken);
        if (!roomResult.Succeeded || roomResult.Value == Guid.Empty)
        {
            return Result<Guid>.Failure(roomResult.Error ?? "Không còn phòng trống cho khung giờ này.");
        }

        var appointment = new Appointment
        {
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            ServiceId = request.ServiceId,
            RoomId = roomResult.Value,
            AppointmentDate = request.AppointmentDate,
            StartTime = request.StartTime,
            EndTime = endTime,
            PatientNote = request.PatientNote,
            Status = AppointmentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Appointments.Add(appointment);
        dbContext.AppointmentStatusHistory.Add(new AppointmentStatusHistory
        {
            Appointment = appointment,
            NewStatus = AppointmentStatus.Pending,
            ChangedByUserId = request.CreatedByUserId,
            ChangedAt = DateTime.UtcNow,
            Note = "Tạo lịch hẹn"
        });
        dbContext.Notifications.Add(new Notification
        {
            UserId = patient.UserId,
            Title = "Đã nhận yêu cầu đặt lịch",
            Message = $"Lịch hẹn {service.Name} ngày {request.AppointmentDate:dd/MM/yyyy} lúc {request.StartTime:HH\\:mm} đang chờ xác nhận.",
            Type = NotificationType.Appointment,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(appointment.Id);
    }

    public async Task<IReadOnlyList<AppointmentListItemDto>> GetPatientAppointmentsAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        var appointments = await dbContext.Appointments
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Include(x => x.Service)
            .Include(x => x.Room)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.AppointmentDate)
            .ThenByDescending(x => x.StartTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(x => x.ToListItem()).ToList();
    }

    public async Task<AppointmentDetailDto?> GetAppointmentDetailAsync(Guid appointmentId, Guid? patientId = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Appointments
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Include(x => x.Service)
            .Include(x => x.Room)
            .Include(x => x.Invoice)
            .Include(x => x.TreatmentRecord)!.ThenInclude(x => x!.Prescription)!.ThenInclude(x => x!.Items)
            .Include(x => x.StatusHistory).ThenInclude(x => x.ChangedByUser)
            .AsQueryable();

        if (patientId.HasValue)
        {
            query = query.Where(x => x.PatientId == patientId.Value);
        }

        var appointment = await query.FirstOrDefaultAsync(x => x.Id == appointmentId, cancellationToken);
        if (appointment is null)
        {
            return null;
        }

        var prescription = appointment.TreatmentRecord?.Prescription;
        return new AppointmentDetailDto
        {
            Id = appointment.Id,
            AppointmentDate = appointment.AppointmentDate,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            PatientName = appointment.Patient.User.FullName,
            DoctorName = appointment.Doctor.User.FullName,
            ServiceName = appointment.Service.Name,
            RoomName = appointment.Room.RoomName,
            Status = appointment.Status,
            PatientNote = appointment.PatientNote,
            CancelReason = appointment.CancelReason,
            Invoice = appointment.Invoice is null
                ? null
                : new InvoiceSummaryDto(appointment.Invoice.Id, appointment.Invoice.TotalAmount, appointment.Invoice.DiscountAmount, appointment.Invoice.FinalAmount, appointment.Invoice.Status, appointment.Invoice.CreatedAt, appointment.Invoice.PaidAt),
            Treatment = appointment.TreatmentRecord is null
                ? null
                : new TreatmentSummaryDto(appointment.TreatmentRecord.Id, appointment.TreatmentRecord.Diagnosis, appointment.TreatmentRecord.TreatmentDescription, appointment.TreatmentRecord.DoctorNote, appointment.TreatmentRecord.FollowUpDate, appointment.TreatmentRecord.CreatedAt),
            Prescription = prescription is null
                ? null
                : new PrescriptionSummaryDto(prescription.Id, prescription.Note, prescription.CreatedAt, prescription.Items.Select(i => new PrescriptionItemDto(i.MedicineName, i.Dosage, i.Frequency, i.Duration, i.Instruction)).ToList()),
            History = appointment.StatusHistory
                .OrderByDescending(x => x.ChangedAt)
                .Select(x => new AppointmentStatusHistoryDto(x.OldStatus, x.NewStatus, x.ChangedByUser.FullName, x.ChangedAt, x.Note))
                .ToList()
        };
    }

    public async Task<Result> CancelAppointmentAsync(Guid appointmentId, Guid changedByUserId, string reason, CancellationToken cancellationToken = default)
    {
        var appointment = await dbContext.Appointments.Include(x => x.Patient).FirstOrDefaultAsync(x => x.Id == appointmentId, cancellationToken);
        if (appointment is null)
        {
            return Result.Failure("Không tìm thấy lịch hẹn.");
        }

        if (appointment.Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled)
        {
            return Result.Failure("Không thể hủy lịch hẹn đã hoàn tất hoặc đã hủy.");
        }

        var oldStatus = appointment.Status;
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelReason = reason;
        dbContext.AppointmentStatusHistory.Add(new AppointmentStatusHistory
        {
            AppointmentId = appointment.Id,
            OldStatus = oldStatus,
            NewStatus = AppointmentStatus.Cancelled,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Note = reason
        });
        dbContext.Notifications.Add(new Notification
        {
            UserId = appointment.Patient.UserId,
            Title = "Lịch hẹn đã hủy",
            Message = $"Lịch hẹn ngày {appointment.AppointmentDate:dd/MM/yyyy} lúc {appointment.StartTime:HH\\:mm} đã được hủy. Lý do: {reason}",
            Type = NotificationType.Appointment,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<Result<Guid>> ResolveRoomAsync(Guid? requestedRoomId, DateOnly date, TimeOnly startTime, TimeOnly endTime, CancellationToken cancellationToken)
    {
        var rooms = await dbContext.Rooms
            .AsNoTracking()
            .Where(x => x.IsActive && (!requestedRoomId.HasValue || x.Id == requestedRoomId.Value))
            .OrderBy(x => x.RoomName)
            .ToListAsync(cancellationToken);

        foreach (var room in rooms)
        {
            var hasConflict = await dbContext.Appointments.AnyAsync(x =>
                x.RoomId == room.Id &&
                x.AppointmentDate == date &&
                BlockingStatuses.Contains(x.Status) &&
                x.StartTime < endTime &&
                startTime < x.EndTime,
                cancellationToken);

            if (!hasConflict)
            {
                return Result<Guid>.Success(room.Id);
            }
        }

        return Result<Guid>.Failure(requestedRoomId.HasValue ? "Phòng đã được sử dụng trong khung giờ này." : "Không còn phòng trống.");
    }

    private static bool Overlaps(TimeOnly startA, TimeOnly endA, TimeOnly startB, TimeOnly endB)
    {
        return startA < endB && startB < endA;
    }

    private static bool Overlaps(DateTime startA, DateTime endA, DateTime startB, DateTime endB)
    {
        return startA < endB && startB < endA;
    }
}
