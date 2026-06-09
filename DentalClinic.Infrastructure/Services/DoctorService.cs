using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class DoctorService(DentalClinicDbContext dbContext, InvoiceWorkflow invoiceWorkflow) : IDoctorService
{
    public async Task<DoctorDashboardDto> GetDashboardAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var doctorName = await dbContext.Doctors
            .Where(x => x.Id == doctorId)
            .Select(x => x.User.FullName)
            .FirstOrDefaultAsync(cancellationToken) ?? "Bác sĩ";

        var schedule = await GetTodayAppointmentsAsync(doctorId, cancellationToken);
        var revenue = await dbContext.Invoices
            .AsNoTracking()
            .Where(x => x.Appointment.DoctorId == doctorId && x.Appointment.AppointmentDate == today && x.Status == InvoiceStatus.Paid)
            .SumAsync(x => (decimal?)x.FinalAmount, cancellationToken) ?? 0m;

        return new DoctorDashboardDto(
            doctorName,
            schedule.Count,
            schedule.Count(x => x.Status == AppointmentStatus.CheckedIn),
            schedule.Count(x => x.Status == AppointmentStatus.Completed),
            revenue,
            schedule);
    }

    public async Task<IReadOnlyList<AppointmentListItemDto>> GetTodayAppointmentsAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var appointments = await dbContext.Appointments
            .AsNoTracking()
            .Include(x => x.Patient).ThenInclude(x => x.User)
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Include(x => x.Service)
            .Include(x => x.Room)
            .Where(x => x.DoctorId == doctorId && x.AppointmentDate == today)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(x => x.ToListItem()).ToList();
    }

    public async Task<PatientClinicalProfileDto?> GetPatientDetailAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        var patient = await dbContext.Patients
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.TreatmentRecords).ThenInclude(x => x.Prescription)!.ThenInclude(x => x!.Items)
            .FirstOrDefaultAsync(x => x.Id == patientId, cancellationToken);

        if (patient is null)
        {
            return null;
        }

        var treatments = patient.TreatmentRecords
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TreatmentSummaryDto(x.Id, x.Diagnosis, x.TreatmentDescription, x.DoctorNote, x.FollowUpDate, x.CreatedAt))
            .ToList();

        var prescriptions = patient.TreatmentRecords
            .Where(x => x.Prescription is not null)
            .Select(x => x.Prescription!)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new PrescriptionSummaryDto(x.Id, x.Note, x.CreatedAt, x.Items.Select(i => new PrescriptionItemDto(i.MedicineName, i.Dosage, i.Frequency, i.Duration, i.Instruction)).ToList()))
            .ToList();

        return new PatientClinicalProfileDto(
            patient.Id,
            patient.User.FullName,
            patient.User.Email,
            patient.User.PhoneNumber,
            patient.DateOfBirth,
            patient.Gender.ToString(),
            patient.Address,
            patient.AllergyNote,
            patient.MedicalHistory,
            treatments,
            prescriptions);
    }

    public async Task<Result<Guid>> AddTreatmentRecordAsync(TreatmentRecordRequest request, CancellationToken cancellationToken = default)
    {
        var appointment = await dbContext.Appointments.FirstOrDefaultAsync(x => x.Id == request.AppointmentId && x.DoctorId == request.DoctorId, cancellationToken);
        if (appointment is null)
        {
            return Result<Guid>.Failure("Không tìm thấy lịch hẹn của bác sĩ.");
        }

        var record = await dbContext.TreatmentRecords.FirstOrDefaultAsync(x => x.AppointmentId == request.AppointmentId, cancellationToken);
        if (record is null)
        {
            record = new TreatmentRecord
            {
                AppointmentId = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                CreatedAt = DateTime.UtcNow
            };
            dbContext.TreatmentRecords.Add(record);
        }

        record.Diagnosis = request.Diagnosis;
        record.TreatmentDescription = request.TreatmentDescription;
        record.DoctorNote = request.DoctorNote;
        record.FollowUpDate = request.FollowUpDate;

        if (appointment.Status is AppointmentStatus.CheckedIn or AppointmentStatus.Confirmed)
        {
            appointment.Status = AppointmentStatus.InProgress;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(record.Id);
    }

    public async Task<Result<Guid>> AddPrescriptionAsync(PrescriptionRequest request, CancellationToken cancellationToken = default)
    {
        var treatment = await dbContext.TreatmentRecords
            .Include(x => x.Prescription)!.ThenInclude(x => x!.Items)
            .FirstOrDefaultAsync(x => x.Id == request.TreatmentRecordId && x.DoctorId == request.DoctorId, cancellationToken);

        if (treatment is null)
        {
            return Result<Guid>.Failure("Không tìm thấy hồ sơ điều trị.");
        }

        var prescription = treatment.Prescription;
        if (prescription is null)
        {
            prescription = new Prescription
            {
                TreatmentRecordId = treatment.Id,
                PatientId = treatment.PatientId,
                DoctorId = treatment.DoctorId,
                CreatedAt = DateTime.UtcNow
            };
            dbContext.Prescriptions.Add(prescription);
        }
        else
        {
            dbContext.PrescriptionItems.RemoveRange(prescription.Items);
        }

        prescription.Note = request.Note;
        prescription.Items = request.Items.Select(x => new PrescriptionItem
        {
            MedicineName = x.MedicineName,
            Dosage = x.Dosage,
            Frequency = x.Frequency,
            Duration = x.Duration,
            Instruction = x.Instruction
        }).ToList();

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(prescription.Id);
    }

    public async Task<Result> CompleteAppointmentAsync(Guid appointmentId, Guid doctorId, Guid changedByUserId, CancellationToken cancellationToken = default)
    {
        var appointment = await dbContext.Appointments.FirstOrDefaultAsync(x => x.Id == appointmentId && x.DoctorId == doctorId, cancellationToken);
        if (appointment is null)
        {
            return Result.Failure("Không tìm thấy lịch hẹn.");
        }

        var hasTreatment = await dbContext.TreatmentRecords.AnyAsync(x => x.AppointmentId == appointmentId, cancellationToken);
        if (!hasTreatment)
        {
            return Result.Failure("Vui lòng thêm chẩn đoán/ghi chú điều trị trước khi hoàn tất.");
        }

        var oldStatus = appointment.Status;
        appointment.Status = AppointmentStatus.Completed;
        dbContext.AppointmentStatusHistory.Add(new()
        {
            AppointmentId = appointment.Id,
            OldStatus = oldStatus,
            NewStatus = AppointmentStatus.Completed,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Note = "Bác sĩ hoàn tất khám"
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        var invoice = await invoiceWorkflow.CreateForAppointmentAsync(appointmentId, cancellationToken);
        return invoice.Succeeded ? Result.Success() : Result.Failure(invoice.Error ?? "Không thể tạo hóa đơn.");
    }

    public async Task<IReadOnlyList<DoctorScheduleDto>> GetScheduleAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        return await dbContext.DoctorSchedules
            .AsNoTracking()
            .Include(x => x.Doctor).ThenInclude(x => x.User)
            .Where(x => x.DoctorId == doctorId)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .Select(x => new DoctorScheduleDto(x.Id, x.DoctorId, x.Doctor.User.FullName, x.DayOfWeek, x.StartTime, x.EndTime, x.SlotDurationMinutes, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}
