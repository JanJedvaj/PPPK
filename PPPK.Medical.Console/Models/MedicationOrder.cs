using System.ComponentModel.DataAnnotations;

namespace PPPK.Medical.Console.Models;

public class MedicationOrder
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int MedicationId { get; set; }
    public Medication Medication { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Dose { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Frequency { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
