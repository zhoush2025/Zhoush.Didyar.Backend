using Didyar.Application.Repositories.Tozin;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.VehicleTypes;
using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Tozin;

public class VehicleTypeRepository
	: BaseRepository<VehicleType>, IVehicleTypeRepository
{
	private readonly DatabaseContext _context;

	public VehicleTypeRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<VehicleTypeDto> GetById(Guid vehicleTypeId, Guid companyId)
	{
		var res = await _context.VehicleTypes
			.Where(x => x.VehicleTypeId == vehicleTypeId &&
						x.CompanyId == companyId)
			.Select(x => new VehicleTypeDto
			{
				VehicleTypeId = x.VehicleTypeId,
				Title = x.Title,
				TozinPrice = x.TozinPrice
			})
			.FirstOrDefaultAsync();

		return res;
	}

	public async ValueTask<List<VehicleTypeListDto>> GetVehicleTypes(
		Guid companyId)
	{
		var res =  await _context.VehicleTypes
			.Where(x => x.CompanyId == companyId)
			.OrderBy(x => x.Title)
			.Select(x => new VehicleTypeListDto
			{
				VehicleTypeId = x.VehicleTypeId,
				Title = x.Title,
				TozinPrice = x.TozinPrice
			})
			.ToListAsync();

		foreach (var item in res)
		{
			item.TozinPriceText = item.TozinPrice.HasValue
				? $"{item.TozinPrice.Value:N0} تومان"
				: "تعریف نشده";
		}

		return res;
	}

	public async ValueTask<List<VehicleTypeItemListDto>> GetItemList(
		Guid companyId)
	{
		return await _context.VehicleTypes
			.Where(x => x.CompanyId == companyId)
			.OrderBy(x => x.Title)
			.Select(x => new VehicleTypeItemListDto
			{
				Id = x.VehicleTypeId,
				Text = x.Title
			})
			.ToListAsync();
	}

	public async ValueTask<PaginationResponseDto<VehicleTypeListDto>> GetList(
		VehicleTypeListRequestDto model, Guid companyId)
	{
		var query = _context.VehicleTypes
			.Where(x => x.CompanyId == companyId);

		if (!string.IsNullOrWhiteSpace(model.Filter))
		{
			var filter = model.Filter.Trim().ToLower();

			query = query.Where(x =>
				(x.Title ?? "").ToLower().Contains(filter));
		}

		var result = query
			.OrderBy(x => x.Title)
			.Select(x => new VehicleTypeListDto
			{
				VehicleTypeId = x.VehicleTypeId,
				Title = x.Title,
				TozinPrice = x.TozinPrice
			});

		var paginatedResult = await PaginationHelper.PaginateAsync(
			result, model, CancellationToken.None);

		foreach (var item in paginatedResult.Data)
		{
			item.TozinPriceText = item.TozinPrice.HasValue
				? $"{item.TozinPrice.Value:N0} تومان"
				: "تعریف نشده";
		}

		return paginatedResult;
	}
}
