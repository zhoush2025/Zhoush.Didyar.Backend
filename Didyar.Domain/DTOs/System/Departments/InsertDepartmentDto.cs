using Didyar.Domain.DTOs.System.Groups;

namespace Didyar.Domain.DTOs.System.Departments;

public class InsertDepartmentDto
{
	public required string Name { get; set; }

	public Guid? ManagerPersonId { get; set; }

	public Guid? ParentId { get; set; }

	public List<Guid> GateIds { get; set; }

	public List<Guid> PersonIds { get; set; }

	public List<Guid> VehicleIds { get; set; }
}
