using System.ComponentModel.DataAnnotations;

namespace PPPK.Medical.Console.Models;

public class AppSetting
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Value { get; set; } = string.Empty;
}
