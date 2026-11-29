namespace Didyar.Domain.DTOs.Core.Softwares;

public class SoftwareListDto
{
	public Guid SoftwareId { get; set; }

	public string Title { get; set; }

	public string Code { get; set; }

	public DateTime? LastPingDateTime { get; set; }

	public string? LastPointDateTimeFa { get; set; }

	public int PingInterval { get; set; }
}
