using Didyar.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.DTOs.Identity.Account;

public class LoginUserDto
{
	[Display(Name = "نام کاربری")]
	[Required(ErrorMessage = ValidationMessages.RequiredMessage)]
	public string? Username { get; set; }

	[Display(Name = "کلمه عبور")]
	[Required(ErrorMessage = ValidationMessages.RequiredMessage)]
	public string? Password { get; set; }

	public bool IsDemo { get; set; } = false;
}
