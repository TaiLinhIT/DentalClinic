using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Common;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Services;

public sealed class AuthService(DentalClinicDbContext dbContext) : IAuthService
{
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public async Task<Result<AuthenticatedUserDto>> AuthenticateAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var user = await dbContext.Users
            .Include(x => x.Patient)
            .Include(x => x.Doctor)
            .FirstOrDefaultAsync(x => x.Email == email && x.IsActive, cancellationToken);

        if (user is null)
        {
            return Result<AuthenticatedUserDto>.Failure("Email hoặc mật khẩu không đúng.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Result<AuthenticatedUserDto>.Failure("Email hoặc mật khẩu không đúng.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result<AuthenticatedUserDto>.Success(ToAuthenticatedUser(user));
    }

    public async Task<Result<AuthenticatedUserDto>> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            return Result<AuthenticatedUserDto>.Failure("Email đã được sử dụng.");
        }

        var user = new AppUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber,
            Role = UserRole.Patient,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        var patient = new Patient
        {
            User = user,
            Gender = Gender.Unknown
        };

        dbContext.Users.Add(user);
        dbContext.Patients.Add(patient);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<AuthenticatedUserDto>.Success(ToAuthenticatedUser(user, patient.Id, null));
    }

    public async Task<Result> CompletePatientProfileAsync(PatientProfileRequest request, CancellationToken cancellationToken = default)
    {
        var patient = await dbContext.Patients.FirstOrDefaultAsync(x => x.Id == request.PatientId, cancellationToken);
        if (patient is null)
        {
            return Result.Failure("Không tìm thấy hồ sơ bệnh nhân.");
        }

        patient.DateOfBirth = request.DateOfBirth;
        patient.Gender = request.Gender;
        patient.Address = request.Address;
        patient.AllergyNote = request.AllergyNote;
        patient.MedicalHistory = request.MedicalHistory;
        patient.EmergencyContactName = request.EmergencyContactName;
        patient.EmergencyContactPhone = request.EmergencyContactPhone;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<AuthenticatedUserDto?> GetUserContextAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Patient)
            .Include(x => x.Doctor)
            .FirstOrDefaultAsync(x => x.Id == userId && x.IsActive, cancellationToken);

        return user is null ? null : ToAuthenticatedUser(user);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static AuthenticatedUserDto ToAuthenticatedUser(AppUser user)
    {
        return ToAuthenticatedUser(user, user.Patient?.Id, user.Doctor?.Id);
    }

    private static AuthenticatedUserDto ToAuthenticatedUser(AppUser user, Guid? patientId, Guid? doctorId)
    {
        return new AuthenticatedUserDto(user.Id, user.FullName, user.Email, user.Role, patientId, doctorId);
    }
}
