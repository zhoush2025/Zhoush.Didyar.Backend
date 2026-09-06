namespace Didyar.Domain.Entities.Identity;

public class Setting : BaseEntity
{
	public Guid SettingId { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }

	public Guid? CompanyId { get; set; }
}
