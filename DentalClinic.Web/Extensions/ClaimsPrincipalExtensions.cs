using System.Security.Claims;

namespace DentalClinic.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        return Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
    }

    public static Guid? GetPatientId(this ClaimsPrincipal user)
    {
        return Guid.TryParse(user.FindFirstValue("patient_id"), out var id) ? id : null;
    }

    public static Guid? GetDoctorId(this ClaimsPrincipal user)
    {
        return Guid.TryParse(user.FindFirstValue("doctor_id"), out var id) ? id : null;
    }
}
