using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Core;

public class Gate : BaseEntity
{
	[Key]
	public Guid GateId { get; set; }

	public Guid CompanyId { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }


	public ICollection<Camera> InputCameras { get; set; }
	public ICollection<Camera> OutputCameras { get; set; }
}
