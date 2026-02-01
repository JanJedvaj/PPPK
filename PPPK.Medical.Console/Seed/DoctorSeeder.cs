using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Seed;

public static class DoctorSeeder
{
    private const string SeedKey = "DoctorsSeeded";

    public static async Task SeedAsync(MedicalDbContext db)
    {
        var already = await db.AppSettings
            .AsNoTracking()
            .AnyAsync(x => x.Key == SeedKey && x.Value == "true");

        if (already) return;

        if (!await db.Doctors.AnyAsync())
        {
            db.Doctors.AddRange(
                new Doctor { FirstName = "Ana", LastName = "Anić", Specialization = "Radiology" },
                new Doctor { FirstName = "Marko", LastName = "Marić", Specialization = "Dermatology" },
                new Doctor { FirstName = "Ivana", LastName = "Ivić", Specialization = "Cardiology" }
            );
        }

        db.AppSettings.Add(new AppSetting { Key = SeedKey, Value = "true" });

        await db.SaveChangesAsync();
    }
}
