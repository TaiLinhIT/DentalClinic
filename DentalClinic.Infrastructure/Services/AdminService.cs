using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class AdminService(DentalClinicDbContext dbContext) : IAdminService
{
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var firstDay = new DateOnly(today.Year, today.Month, 1);
        var nextMonth = firstDay.AddMonths(1);

        var appointmentsThisMonth = await dbContext.Appointments.CountAsync(x => x.AppointmentDate >= firstDay && x.AppointmentDate < nextMonth, cancellationToken);
        var cancelledThisMonth = await dbContext.Appointments.CountAsync(x => x.AppointmentDate >= firstDay && x.AppointmentDate < nextMonth && x.Status == AppointmentStatus.Cancelled, cancellationToken);
        var revenue = await dbContext.Invoices.Where(x => x.CreatedAt.Month == today.Month && x.CreatedAt.Year == today.Year && x.Status == InvoiceStatus.Paid).SumAsync(x => (decimal?)x.FinalAmount, cancellationToken) ?? 0m;

        return new AdminDashboardDto(
            await dbContext.Users.CountAsync(cancellationToken),
            await dbContext.Doctors.CountAsync(cancellationToken),
            await dbContext.Services.CountAsync(x => x.IsActive, cancellationToken),
            await dbContext.Rooms.CountAsync(x => x.IsActive, cancellationToken),
            appointmentsThisMonth,
            revenue,
            appointmentsThisMonth == 0 ? 0 : Math.Round(cancelledThisMonth * 100m / appointmentsThisMonth, 1));
    }

    public async Task<IReadOnlyList<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .OrderBy(x => x.Role)
            .ThenBy(x => x.FullName)
            .Select(x => new UserListItemDto(x.Id, x.FullName, x.Email, x.PhoneNumber, x.Role, x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Guid>> CreateDoctorAsync(CreateDoctorRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            return Result<Guid>.Failure("Email bác sĩ đã tồn tại.");
        }

        if (await dbContext.Doctors.AnyAsync(x => x.LicenseNumber == request.LicenseNumber, cancellationToken))
        {
            return Result<Guid>.Failure("Số giấy phép đã tồn tại.");
        }

        var user = new AppUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber,
            Role = UserRole.Doctor,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        var doctor = new Doctor
        {
            User = user,
            Specialty = request.Specialty,
            Bio = request.Bio,
            LicenseNumber = request.LicenseNumber,
            YearsOfExperience = request.YearsOfExperience,
            ConsultationFee = request.ConsultationFee,
            IsAvailable = true
        };

        dbContext.Doctors.Add(doctor);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(doctor.Id);
    }

    public async Task<IReadOnlyList<DoctorOptionDto>> GetDoctorsAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Doctors
            .AsNoTracking()
            .Include(x => x.User)
            .OrderBy(x => x.User.FullName)
            .Select(x => new DoctorOptionDto(x.Id, x.UserId, x.User.FullName, x.Specialty, x.Bio ?? "", x.YearsOfExperience, x.ConsultationFee, x.User.AvatarUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceOptionDto>> GetServicesAsync(bool includeInactive = true, CancellationToken cancellationToken = default)
    {
        return await dbContext.Services
            .AsNoTracking()
            .Where(x => includeInactive || x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new ServiceOptionDto(x.Id, x.Name, x.Description ?? "", x.DurationMinutes, x.Price, x.IconUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Guid>> SaveServiceAsync(ServiceEditDto request, CancellationToken cancellationToken = default)
    {
        Service service;
        if (request.Id.HasValue)
        {
            service = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == request.Id.Value, cancellationToken)
                ?? throw new InvalidOperationException("Service not found.");
        }
        else
        {
            service = new Service();
            dbContext.Services.Add(service);
        }

        service.Name = request.Name.Trim();
        service.Description = request.Description;
        service.DurationMinutes = request.DurationMinutes;
        service.Price = request.Price;
        service.IconUrl = request.IconUrl;
        service.IsActive = request.IsActive;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(service.Id);
    }

    public async Task<IReadOnlyList<RoomOptionDto>> GetRoomsAsync(bool includeInactive = true, CancellationToken cancellationToken = default)
    {
        return await dbContext.Rooms
            .AsNoTracking()
            .Where(x => includeInactive || x.IsActive)
            .OrderBy(x => x.RoomName)
            .Select(x => new RoomOptionDto(x.Id, x.RoomName, x.Description ?? ""))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Guid>> SaveRoomAsync(RoomEditDto request, CancellationToken cancellationToken = default)
    {
        Room room;
        if (request.Id.HasValue)
        {
            room = await dbContext.Rooms.FirstOrDefaultAsync(x => x.Id == request.Id.Value, cancellationToken)
                ?? throw new InvalidOperationException("Room not found.");
        }
        else
        {
            room = new Room();
            dbContext.Rooms.Add(room);
        }

        room.RoomName = request.RoomName.Trim();
        room.Description = request.Description;
        room.IsActive = request.IsActive;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(room.Id);
    }

    public async Task<IReadOnlyList<DoctorScheduleDto>> GetSchedulesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.DoctorSchedules
            .AsNoTracking()
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .OrderBy(x => x.Doctor.User.FullName)
            .ThenBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .Select(x => new DoctorScheduleDto(x.Id, x.DoctorId, x.Doctor.User.FullName, x.DayOfWeek, x.StartTime, x.EndTime, x.SlotDurationMinutes, x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Guid>> SaveScheduleAsync(DoctorScheduleEditDto request, CancellationToken cancellationToken = default)
    {
        DoctorSchedule schedule;
        if (request.Id.HasValue)
        {
            schedule = await dbContext.DoctorSchedules.FirstOrDefaultAsync(x => x.Id == request.Id.Value, cancellationToken)
                ?? throw new InvalidOperationException("Schedule not found.");
        }
        else
        {
            schedule = new DoctorSchedule();
            dbContext.DoctorSchedules.Add(schedule);
        }

        schedule.DoctorId = request.DoctorId;
        schedule.DayOfWeek = request.DayOfWeek;
        schedule.StartTime = request.StartTime;
        schedule.EndTime = request.EndTime;
        schedule.SlotDurationMinutes = request.SlotDurationMinutes;
        schedule.IsActive = request.IsActive;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(schedule.Id);
    }

    public async Task<IReadOnlyList<AppointmentListItemDto>> GetAppointmentsAsync(CancellationToken cancellationToken = default)
    {
        var appointments = await dbContext.Appointments
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Include(x => x.Service)
            .Include(x => x.Room)
            .OrderByDescending(x => x.AppointmentDate)
            .ThenBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(x => x.ToListItem()).ToList();
    }

    public async Task<IReadOnlyList<KeyValuePair<string, string>>> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Settings
            .AsNoTracking()
            .OrderBy(x => x.SettingKey)
            .Select(x => new KeyValuePair<string, string>(x.SettingKey, x.SettingValue))
            .ToListAsync(cancellationToken);
    }
}
