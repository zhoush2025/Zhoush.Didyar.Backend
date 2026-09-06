namespace Didyar.Domain.Entities.Identity;

public class Company : BaseEntity
{
	public Guid CompanyId { get; set; }

	public string Name { get; set; }

	public string Code { get; set; }
}
