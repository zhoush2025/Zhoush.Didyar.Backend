using Didyar.Domain.DTOs.Reports.Attendances;

namespace Didyar.Application.Repositories.Reports;

public interface IReportRepository
{
	Task<List<GetPersonnelAttendanceResponseDto>> GetPersonnelAttendance(GetPersonnelAttendanceRequestDto input, Guid companyId);

	Task<List<T>> ExecuteQuery<T>(string sql, object? parameters = null);
}
