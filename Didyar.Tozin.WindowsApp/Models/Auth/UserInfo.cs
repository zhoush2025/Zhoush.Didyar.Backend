namespace Didyar.Tozin.WindowsApp.Models.Auth;

public class UserInfo
{
	public string FullName { get; set; } = string.Empty;
	public string Role { get; set; } = string.Empty;
	public bool IsPowerUser { get; set; }
	public Guid CompanyId { get; set; }
}