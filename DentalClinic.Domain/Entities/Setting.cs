using DentalClinic.Domain.Common;

namespace DentalClinic.Domain.Entities;

public class Setting : BaseEntity
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
}
