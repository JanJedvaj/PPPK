using System.ComponentModel.DataAnnotations;

namespace PPPK.Medical.Console.Models;

public class Patient
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(11)]
    public string Oib { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public Gender Gender { get; set; } = Gender.Unknown;

    [MaxLength(200)]
    public string ResidenceAddress { get; set; } = string.Empty;

    [MaxLength(200)]
    public string PermanentAddress { get; set; } = string.Empty;

    public ICollection<PatientCondition> Conditions { get; set; } = new List<PatientCondition>();
    public ICollection<MedicationOrder> Medications { get; set; } = new List<MedicationOrder>();
    public ICollection<SpecialistAppointment> Appointments { get; set; } = new List<SpecialistAppointment>();
}
