namespace PPPK.Medical.Console.Models;

public class PatientCondition
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int ConditionId { get; set; }
    public Condition Condition { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
