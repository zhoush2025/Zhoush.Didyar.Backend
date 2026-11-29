namespace Didyar.Domain.Entities.Tozin;

public class Station : BaseEntity
{
	public Guid StationId { get; set; }

	public string Name { get; set; }

	public string CameraRTSP { get; set; }

	public string Description { get; set; }

	public string COM { get; set; }

	public int BaudRate { get; set; }

	public int DataBits { get; set; }

	public Guid CompanyId { get; set; }
}
