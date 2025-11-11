namespace GremioDeIpu.Domain.Entities;

public class SystemSetting : EntityBase
{
    public string SettingKey { get; set; }
    public string? SettingValue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}