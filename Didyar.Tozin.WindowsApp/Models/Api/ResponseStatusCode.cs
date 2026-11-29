using System.ComponentModel.DataAnnotations;

namespace Didyar.Tozin.WindowsApp.Models.Api;

public enum ResponseStatusCode
{
	[Display(Name = "عملیات با موفقیت انجام شد")]
	Success = 200,

	[Display(Name = "پارامتر های ارسالی معتبر نیستند")]
	BadRequest = 400,

	[Display(Name = "خطا در اعتبارسنجی فرم")]
	FormValidationFailed = 403,

	[Display(Name = "داده ای یافت نشد")]
	NotFound = 404,

	[Display(Name = "خطای سرور")]
	InternalServerError = 500
}
