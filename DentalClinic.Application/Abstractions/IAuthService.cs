using DentalClinic.Application.Common;
using DentalClinic.Application.Models;

namespace DentalClinic.Application.Abstractions;

public interface IAuthService
{
    Task<Result<AuthenticatedUserDto>> AuthenticateAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<Result<AuthenticatedUserDto>> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default);
    Task<Result> CompletePatientProfileAsync(PatientProfileRequest request, CancellationToken cancellationToken = default);
    Task<AuthenticatedUserDto?> GetUserContextAsync(Guid userId, CancellationToken cancellationToken = default);
}
