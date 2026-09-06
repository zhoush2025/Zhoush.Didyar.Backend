namespace Didyar.Domain.DTOs.System.BasicDatas;

public class BasicDataListDto
{
	public Guid BasicDataId { get; set; }

	public string Text { get; set; }

	public string? Code { get; set; }

	public bool Editable { get; set; }
}
