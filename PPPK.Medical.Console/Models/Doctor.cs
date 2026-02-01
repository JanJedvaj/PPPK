using System.ComponentModel.DataAnnotations;

namespace PPPK.Medical.Console.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Specialization { get; set; } = string.Empty;

    public ICollection<SpecialistAppointment> Appointments { get; set; } = new List<SpecialistAppointment>();
}
