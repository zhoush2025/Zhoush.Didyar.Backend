using Didyar.Domain.DTOs.Data.Dashboard;

namespace Didyar.Application.Repositories.Data;

public interface IDashboardRepository
{
	ValueTask<DashboardDataDto> GetDashboardData(Guid companyId);
}
