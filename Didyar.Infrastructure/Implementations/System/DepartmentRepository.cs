using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Departments;
using Didyar.Domain.DTOs.System.Groups;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.System;

public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
{
	private readonly DatabaseContext _context;
	public DepartmentRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<DepartmentDto> GetById(Guid departmentId)
	{
		var res = await _context
			.Departments
			.Where(g => g.DepartmentId == departmentId)
			.Include(x => x.Gates)
			.Include(x => x.Persons)
			.Select(x => new DepartmentDto()
			{
				DepartmentId = departmentId,
				Name = x.Name,
				GateIds = x.Gates.Select(x => x.GateId).ToList(),
				PersonIds = x.Persons.Select(x => x.PersonId).ToList(),
				VehicleIds = x.Vehicles.Select(x => x.VehicleId).ToList(),
				ManagerPersonId = x.ManagerPersonId
			}).FirstOrDefaultAsync();

		return res;
	}

	public async ValueTask<List<DepartmentItemListDto>> GetItemList(Guid companyId)
	{
		var parentDepartmentId = Guid.Parse("11111111-1111-1111-1111-111111111111");

		var res = await _context.Departments
		.Where(x => x.CompanyId == companyId && x.DepartmentId != parentDepartmentId)
		.OrderBy(x => x.ParentId)
		.ThenBy(x => x.Name)
			.Select(x => new DepartmentItemListDto()
			{
				Id = x.DepartmentId,
				Text = x.Name,
				ParentId = x.ParentId ?? Guid.Empty
			})
			.ToListAsync();

		return res;
	}

	public async ValueTask<List<DepartmentListDto>> GetList(DepartmentListRequestDto model, Guid companyId)
	{
		var res = await _context.Departments
			.Where(x => (x.CompanyId == Guid.Empty || x.CompanyId == companyId))
			.Select(x => new DepartmentListDto()
			{
				DepartmentId = x.DepartmentId,
				Name = x.Name,
				ParentId = x.ParentId
			}).ToListAsync();

		return res;
	}
}
