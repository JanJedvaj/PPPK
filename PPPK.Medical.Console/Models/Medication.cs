using System.ComponentModel.DataAnnotations;

namespace PPPK.Medical.Console.Models;

public class Medication
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Notes { get; set; }

    public ICollection<MedicationOrder> Orders { get; set; } = new List<MedicationOrder>();
}
