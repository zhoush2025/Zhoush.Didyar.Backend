namespace Didyar.Domain.Entities.Core;

public class Software : BaseEntity
{
	public Guid SoftwareId { get; set; }

	public string Title { get; set; }

	public string Code { get; set; }

	public DateTime? LastPingDateTime { get; set; }

	public int PingInterval { get; set; }

	public Guid CompanyId { get; set; }

	public bool IsOfflineAlertSent { get; set; } = false;
}
