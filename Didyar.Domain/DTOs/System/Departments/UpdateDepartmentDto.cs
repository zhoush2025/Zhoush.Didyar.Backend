namespace Didyar.Domain.DTOs.System.Departments;

public class UpdateDepartmentDto : InsertDepartmentDto
{
	public Guid DepartmentId { get; set; }
}
