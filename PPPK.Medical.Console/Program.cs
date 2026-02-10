using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Seed;
using PPPK.Medical.Console.Services;
using PPPK.Medical.Console.UI;

var services = new ServiceCollection();


//maknut ak ne radi
bool isEfDesignTime =
    AppDomain.CurrentDomain.GetAssemblies()
        .Any(a => a.GetName().Name?.StartsWith("Microsoft.EntityFrameworkCore.Design") == true);

if (isEfDesignTime)
{
    // EF CLI design-time: ne pokreći migracije/seed/UI
    return;
}

// DbContext
services.AddDbContext<MedicalDbContext>(options =>
{
    options.UseNpgsql("Host=127.0.0.1;Port=5433;Database=medical_db;Username=medical_user;Password=medical_pass");
});

// Services
services.AddScoped<PatientService>();
services.AddScoped<ConditionService>();
services.AddScoped<MedicationService>();
services.AddScoped<PatientConditionService>();
services.AddScoped<MedicationOrderService>();
services.AddScoped<AppointmentService>();

// UI
services.AddScoped<Menu>();
services.AddScoped<PatientMenu>();
services.AddScoped<ConditionMenu>();
services.AddScoped<MedicationMenu>();
services.AddScoped<AppointmentMenu>();
services.AddScoped<PatientConditionMenu>();
services.AddScoped<MedicationOrderMenu>();

using var serviceProvider = services.BuildServiceProvider();

// Migrations + Seed
using (var scope = serviceProvider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MedicalDbContext>();

    Console.WriteLine("Applying migrations...");
    var cs = db.Database.GetConnectionString();
    Console.WriteLine($"[DEBUG] Connection string: {cs}");

    await db.Database.MigrateAsync();
    Console.WriteLine("Database ready.");

    await DoctorSeeder.SeedAsync(db);
}

// Start UI
using (var scope = serviceProvider.CreateScope())
{
    var menu = scope.ServiceProvider.GetRequiredService<Menu>();
    await menu.RunAsync();
}
