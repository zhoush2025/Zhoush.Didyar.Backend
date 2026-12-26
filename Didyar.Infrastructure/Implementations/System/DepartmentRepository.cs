using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Core.Vehicles;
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
	private readonly IUserPermissionRepository _userPermissionRepository;
	public DepartmentRepository(DatabaseContext context, IUserPermissionRepository userPermissionRepository) : base(context)
	{
		_context = context;
		_userPermissionRepository = userPermissionRepository;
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

		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Department);

		var res = await _context.Departments
		.Where(x => x.CompanyId == companyId && x.DepartmentId != parentDepartmentId && 
			(userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.DepartmentId))
		)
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
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Department);

		var res = await _context.Departments
			.Include(x => x.Vehicles)
				.ThenInclude(x => x.Vehicle)
					.ThenInclude(x => x.VehicleType)
			.Include(x => x.Vehicles)
				.ThenInclude(x => x.Vehicle)
					.ThenInclude(x => x.Driver)
			.Where(x => x.CompanyId == Guid.Empty || x.CompanyId == companyId &&
				(userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.DepartmentId))
			)
			.Select(x => new DepartmentListDto()
			{
				DepartmentId = x.DepartmentId,
				Name = x.Name,
				ParentId = x.ParentId,
				Vehicles = x.Vehicles.Select(y => new VehicleListDto()
				{
					DriverName = y.Vehicle.Driver.FirstName + " " + y.Vehicle.Driver.LastName,
					P1 = y.Vehicle.P1,
					P2 = y.Vehicle.P2,
					P3 = y.Vehicle.P3,
					P4 = y.Vehicle.P4,
					VehicleType = y.Vehicle.VehicleType.Text,
					VehicleId = y.Vehicle.VehicleId
				}).ToList()
			}).ToListAsync();

		return res;
	}
}
