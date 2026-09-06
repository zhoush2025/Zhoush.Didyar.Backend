using Didyar.Domain.DTOs.Shared;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Helpers;

public static class PaginationHelper
{
	public static async Task<PaginationResponseDto<T>> PaginateAsync<T>(
		IQueryable<T> query,
		PaginationRequestDto paginationRequest,
		CancellationToken cancellationToken = default)
	{
		var totalRecords = await query.CountAsync(cancellationToken);
		var totalPages = (int)Math.Ceiling((double)totalRecords / paginationRequest.PageSize);

		var data = await query
			.Skip((paginationRequest.PageIndex - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync(cancellationToken);

		var totalCount = await query.CountAsync(cancellationToken);

		return new PaginationResponseDto<T>
		{
			Data = data,
			TotalPageCount = totalPages,
			TotalCount = totalCount
		};
	}
}
