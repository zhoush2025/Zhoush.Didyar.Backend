namespace Didyar.Domain.DTOs.System.BasicDatas;

public class BasicDataDto
{
	public Guid BasicDataId { get; set; }

	public required string GroupKey { get; set; }

	public required string Text { get; set; }

	public string? Code { get; set; }

	public bool IsPublic { get; set; }
}
