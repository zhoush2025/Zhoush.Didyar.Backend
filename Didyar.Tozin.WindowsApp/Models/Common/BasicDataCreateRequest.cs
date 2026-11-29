namespace Didyar.Tozin.WindowsApp.Models.Common;

public class BasicDataCreateRequest
{
	public string BasicDataId { get; set; } = string.Empty;
	public string Text { get; set; } = string.Empty;
	public string Code { get; set; } = string.Empty;
	public string GroupKey { get; set; } = string.Empty;
	public bool IsPublic { get; set; } = false;
}