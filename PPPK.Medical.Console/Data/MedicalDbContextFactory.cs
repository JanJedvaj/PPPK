using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PPPK.Medical.Console.Data;

public class MedicalDbContextFactory : IDesignTimeDbContextFactory<MedicalDbContext>
{
    public MedicalDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MedicalDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=medical_db;Username=medical_user;Password=medical_pass"
        );

        return new MedicalDbContext(optionsBuilder.Options);
    }
}
