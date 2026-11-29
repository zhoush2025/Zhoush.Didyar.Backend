using Azure.Core;
using Dapper;
using Didyar.Application.Repositories.Reports;
using Didyar.Domain.DTOs.Reports.Attendances;
using Didyar.Infrastructure.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;

namespace Didyar.Infrastructure.Implementations.Reports;

public class ReportRepository : IReportRepository
{
	private readonly DatabaseContext _databaseContext;

	public ReportRepository(DatabaseContext databaseContext)
	{
		_databaseContext = databaseContext;
	}

	public async Task<List<T>> ExecuteQuery<T>(string sql, object? parameters = null)
	{
		string connectionString = _databaseContext.Database.GetConnectionString()!;

		await using var connection = new SqlConnection(connectionString);

		var result = await connection.QueryAsync<T>(
			sql,
			parameters,
			commandType: CommandType.Text
		);

		return result.ToList();
	}

	public async Task<List<GetPersonnelAttendanceResponseDto>> GetPersonnelAttendance(GetPersonnelAttendanceRequestDto input, Guid companyId)
	{
		string connectionString = _databaseContext.Database.GetConnectionString()!;
		using var connection = new SqlConnection(connectionString);

		var pc = new PersianCalendar();

		char splitChart = input.Date.Contains("-") ? '-' : '/';

		var dateParts = input.Date.Split(splitChart);

		var date = pc.ToDateTime(
			int.Parse(dateParts[0]),
			int.Parse(dateParts[1]),
			int.Parse(dateParts[2]),
			0, 0, 0, 0
		);

		var parameters = new DynamicParameters();
		parameters.Add("@Date", date, DbType.Date);
		parameters.Add("@GateIds",
			input.GateIds?.Any() == true ? string.Join(",", input.GateIds) : null,
		DbType.String);
		parameters.Add("@PersonIds",
			input.PersonIds?.Any() == true ? string.Join(",", input.PersonIds) : null,
		DbType.String);
		parameters.Add("@ShiftIds",
			input.ShiftIds?.Any() == true ? string.Join(",", input.ShiftIds) : null,
		DbType.String);
		parameters.Add("@DepartmentIds",
			input.DepartmentIds?.Any() == true ? string.Join(",", input.DepartmentIds) : null,
			DbType.String);

		parameters.Add("@CompanyId", companyId, DbType.Guid);
		parameters.Add("@FaceRecognitionConfidence",
			input.FaceRecognitionConfidence, DbType.Int32);

		parameters.Add("@PersonnelSortType", (int)input.SortType, DbType.Int32);

		parameters.Add("@SortDirection", (int)input.SortDirection, DbType.Int32);

		parameters.Add("@RemoveGap", input.RemoveGap, DbType.Boolean);

		parameters.Add("@GapMinutes", input.GapMinutes, DbType.Int32);

		var result = await connection.QueryAsync<GetPersonnelAttendanceResponseDto>(
			"[Data].[GetPersonnelAttendance]",
			parameters,
			commandType: CommandType.StoredProcedure
		);

		var res = result.ToList();

		return res;
	}
}
