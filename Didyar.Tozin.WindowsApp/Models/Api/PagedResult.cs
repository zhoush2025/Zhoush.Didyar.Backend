namespace Didyar.Tozin.WindowsApp.Models.Api;

public class PagedResult<T>
{
	public List<T> Data { get; set; } = new();
	public int TotalPageCount { get; set; }
	public int TotalCount { get; set; }
}