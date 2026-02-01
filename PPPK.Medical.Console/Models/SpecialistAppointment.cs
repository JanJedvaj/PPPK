namespace PPPK.Medical.Console.Models;

public class SpecialistAppointment
{
    public int Id { get; set; }

    public SpecialistExamType ExamType { get; set; }

    public DateTime AppointmentAt { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
}
