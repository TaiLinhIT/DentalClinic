using System.Security.Claims;
using AntDesign;
using DentalClinic.Application.Abstractions;
using DentalClinic.Application.Models;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure;
using DentalClinic.Web.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAntDesign();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";
        options.Cookie.Name = "DentalClinic.Auth";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/auth/login", async Task<Results<RedirectHttpResult, BadRequest<string>>> (HttpContext httpContext, IAuthService authService) =>
{
    var form = await httpContext.Request.ReadFormAsync();
    var email = form["email"].ToString();
    var password = form["password"].ToString();
    var returnUrl = form["returnUrl"].ToString();

    var result = await authService.AuthenticateAsync(new LoginRequest(email, password), httpContext.RequestAborted);
    if (!result.Succeeded || result.Value is null)
    {
        return TypedResults.Redirect($"/login?error={Uri.EscapeDataString(result.Error ?? "Đăng nhập không thành công.")}");
    }

    await SignInAsync(httpContext, result.Value);
    return TypedResults.Redirect(IsLocalUrl(returnUrl) ? returnUrl : LandingUrl(result.Value.Role));
});

app.MapPost("/auth/register", async Task<Results<RedirectHttpResult, BadRequest<string>>> (HttpContext httpContext, IAuthService authService) =>
{
    var form = await httpContext.Request.ReadFormAsync();
    var request = new RegisterPatientRequest(
        form["fullName"].ToString(),
        form["email"].ToString(),
        form["password"].ToString(),
        form["phoneNumber"].ToString());

    var result = await authService.RegisterPatientAsync(request, httpContext.RequestAborted);
    if (!result.Succeeded || result.Value is null)
    {
        return TypedResults.Redirect($"/register?error={Uri.EscapeDataString(result.Error ?? "Đăng ký không thành công.")}");
    }

    await SignInAsync(httpContext, result.Value);
    return TypedResults.Redirect("/patient/medical-profile");
});

app.MapGet("/auth/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return TypedResults.Redirect("/");
});

app.Run();

static async Task SignInAsync(HttpContext httpContext, AuthenticatedUserDto user)
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new(ClaimTypes.Name, user.FullName),
        new(ClaimTypes.Email, user.Email),
        new(ClaimTypes.Role, user.Role.ToString())
    };

    if (user.PatientId.HasValue)
    {
        claims.Add(new("patient_id", user.PatientId.Value.ToString()));
    }

    if (user.DoctorId.HasValue)
    {
        claims.Add(new("doctor_id", user.DoctorId.Value.ToString()));
    }

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
}

static string LandingUrl(UserRole role) => role switch
{
    UserRole.Admin => "/admin",
    UserRole.Receptionist => "/reception",
    UserRole.Doctor => "/doctor",
    _ => "/patient"
};

static bool IsLocalUrl(string? url)
{
    return !string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url, UriKind.Relative, out _);
}
