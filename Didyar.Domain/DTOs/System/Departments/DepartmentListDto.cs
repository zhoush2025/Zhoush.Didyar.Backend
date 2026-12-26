using Didyar.Domain.DTOs.Core.Vehicles;

namespace Didyar.Domain.DTOs.System.Departments;

public class DepartmentListDto
{
	public Guid DepartmentId { get; set; }

	public string Name { get; set; }

	public Guid? ParentId { get; set; }

	public List<VehicleListDto> Vehicles { get; set; }
}
