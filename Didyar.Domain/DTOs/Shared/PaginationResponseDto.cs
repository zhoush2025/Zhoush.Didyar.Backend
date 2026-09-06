namespace Didyar.Domain.DTOs.Shared;

public class PaginationResponseDto<T>
{
	public List<T> Data { get; set; }
	public int TotalPageCount { get; set; }
	public int TotalCount { get; set; } = 0;
}