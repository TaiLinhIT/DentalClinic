using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DentalClinic.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DentalClinicDbContext>
{
    public DentalClinicDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DentalClinicDbContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=DentalClinicBookingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True")
            .Options;

        return new DentalClinicDbContext(options);
    }
}
