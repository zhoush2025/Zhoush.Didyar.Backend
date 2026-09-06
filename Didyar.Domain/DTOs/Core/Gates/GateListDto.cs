using Didyar.Domain.Entities.Core;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.DTOs.Core.Gates;

public class GateListDto
{
	[Key]
	public Guid GateId { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public List<string> InputCameras { get; set; }

	public List<string> OutputCameras { get; set; }
}
