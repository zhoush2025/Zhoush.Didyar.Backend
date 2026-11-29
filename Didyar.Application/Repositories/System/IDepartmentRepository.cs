using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Departments;
using Didyar.Domain.Entities.System;

namespace Didyar.Application.Repositories.System;

public interface IDepartmentRepository : IBaseRepository<Department>
{
	ValueTask<List<DepartmentListDto>> GetList(DepartmentListRequestDto model, Guid companyId);

	ValueTask<List<DepartmentItemListDto>> GetItemList(Guid companyId);

	ValueTask<DepartmentDto> GetById(Guid departmentId);
}
