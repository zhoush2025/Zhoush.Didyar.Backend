using Didyar.Domain.Entities.System;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Identity;

public class Person : BaseEntity
{
	[Key]
	public Guid PersonId { get; set; }

	public Guid CompanyId { get; set; }

	public string FirstName { get; set; }

	public string LastName { get; set; }

	public string? NationalCode { get; set; }

	public string? PhoneNumber { get; set; }

	public string? Email { get; set; }

	public string? PersonnelCode { get; set; }

	public string? PushToken { get; set; }

	public string? BaleChatId { get; set; }

	public virtual List<PersonPhoto> Photos { get; set; }

	public virtual User? User { get; set; }


	public virtual List<DepartmentPerson> Departments { get; set; }	
}
