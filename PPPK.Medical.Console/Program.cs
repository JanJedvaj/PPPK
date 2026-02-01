using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PPPK.Medical.Console.Data;
using PPPK.Medical.Console.Seed;
using PPPK.Medical.Console.Services;
using PPPK.Medical.Console.UI;

var services = new ServiceCollection();

// DbContext
services.AddDbContext<MedicalDbContext>(options =>
{
    options.UseNpgsql("Host=localhost;Port=5432;Database=medical_db;Username=medical_user;Password=medical_pass");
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


var serviceProvider = services.BuildServiceProvider();

// Migrations + Seed
using (var scope = serviceProvider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MedicalDbContext>();

    Console.WriteLine("Applying migrations...");
    db.Database.Migrate();
    Console.WriteLine("Database ready.");

    await DoctorSeeder.SeedAsync(db);
}

// Start UI
using (var scope = serviceProvider.CreateScope())
{
    var menu = scope.ServiceProvider.GetRequiredService<Menu>();
    await menu.RunAsync();
}
