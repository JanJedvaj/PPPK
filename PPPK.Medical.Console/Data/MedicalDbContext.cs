using Microsoft.EntityFrameworkCore;
using PPPK.Medical.Console.Models;

namespace PPPK.Medical.Console.Data;

public class MedicalDbContext : DbContext
{
    public MedicalDbContext(DbContextOptions<MedicalDbContext> options) : base(options) { }

    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Condition> Conditions => Set<Condition>();
    public DbSet<PatientCondition> PatientConditions => Set<PatientCondition>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<MedicationOrder> MedicationOrders => Set<MedicationOrder>();
    public DbSet<SpecialistAppointment> SpecialistAppointments => Set<SpecialistAppointment>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.Oib)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
