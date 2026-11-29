using Dapper;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Domain.DTOs.Data.DetectionEvents;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Didyar.Infrastructure.Implementations.Data;

public class DetectionEventRepository : BaseRepository<DetectionEvent>, IDetectionEventRepository
{
	private readonly DatabaseContext _context;
	public DetectionEventRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<PaginationResponseDto<GetDetectionEventListDto>> GetList(GetDetectionEventListRequestDto model, Guid companyId, Guid userId)
	{
		string connectionString = _context.Database.GetConnectionString()!;
		using var connection = new SqlConnection(connectionString);

		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		var parameters = new DynamicParameters();

		parameters.Add("@CompanyId", companyId, DbType.Guid);
		parameters.Add("@FromDate", fromDate, DbType.DateTime);
		parameters.Add("@ToDate", toDate, DbType.DateTime);
		parameters.Add("@AlertIds",
			model.AlertIds.Any() ? string.Join(",", model.AlertIds) : null,
			DbType.String);
		parameters.Add("@FaceRecognitionConfidence", null, DbType.Int32);
		parameters.Add("@ItemType", model.ItemType, DbType.Int32);
		parameters.Add("@UserId", userId, DbType.Guid);
		parameters.Add("@PageIndex", model.PageIndex, DbType.Int32);
		parameters.Add("@PageSize", model.PageSize, DbType.Int32);

		var result = (await connection.QueryAsync<GetDetectionEventListDto>(
			"[Report].[GetDetectionEvent]",
			parameters,
			commandType: CommandType.StoredProcedure)).ToList();

		return new PaginationResponseDto<GetDetectionEventListDto>
		{
			Data = result,
			TotalCount = result.FirstOrDefault()?.TotalCount ?? 0,
		};
	}
}
