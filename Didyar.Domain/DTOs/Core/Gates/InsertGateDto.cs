namespace Didyar.Domain.DTOs.Core.Gates;

public class InsertGateDto
{
	public required string Name { get; set; }

	public string? Description { get; set; }

	public List<Guid>? InputCameras { get; set; }

	public List<Guid>? OutputCameras { get; set; }
}
