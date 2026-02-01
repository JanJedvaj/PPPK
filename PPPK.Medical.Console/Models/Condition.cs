using System.ComponentModel.DataAnnotations;

namespace PPPK.Medical.Console.Models;

public class Condition
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<PatientCondition> PatientConditions { get; set; } = new List<PatientCondition>();
}
