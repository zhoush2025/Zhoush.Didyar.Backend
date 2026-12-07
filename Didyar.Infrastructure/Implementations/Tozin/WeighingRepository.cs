using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Tozin;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.Weighings;
using Didyar.Domain.Entities.Tozin;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;

namespace Didyar.Infrastructure.Implementations.Tozin;

public class WeighingRepository : BaseRepository<Weighing>, IWeighingRepository
{
	private const string CargoTypeGroupKey = "CargoType";

	private readonly DatabaseContext _context;

	public WeighingRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	#region Sync

	public async ValueTask<WeighingSyncResult> Sync(WeighingSyncItem item, Guid deviceId, Guid companyId, Guid userId)
	{
		// در صورت تداخل هم‌زمان (RowVersion یا کلید تکراری) دوباره از اول و با داده‌ی تازه تلاش می‌شود
		for (int attempt = 1; ; attempt++)
		{
			try
			{
				return await SyncCore(item, deviceId, companyId, userId);
			}
			catch (DbUpdateException) when (attempt < 3)
			{
			}
		}
	}

	private async ValueTask<WeighingSyncResult> SyncCore(WeighingSyncItem item, Guid deviceId, Guid companyId, Guid userId)
	{
		_context.ChangeTracker.Clear();

		item.Passes ??= new List<WeighingSyncPass>();

		var validationError = await Validate(item, companyId);
		if (validationError != null)
		{
			return Reject(item.WeighingId, validationError.Value.Code, validationError.Value.Message);
		}

		var weighing = await _context.Weighings
			.IgnoreQueryFilters()
			.Include(x => x.Passes)
			.FirstOrDefaultAsync(x => x.WeighingId == item.WeighingId);

		var itemUpdatedAt = ToUtc(item.UpdatedAt);

		// ---------- ایجاد ----------
		if (weighing == null)
		{
			weighing = new Weighing()
			{
				WeighingId = item.WeighingId,
				CompanyId = companyId,
				Status = item.Status,
				RegisterDateTime = ToUtc(item.CreatedAt),
				ClientUpdateDateTime = itemUpdatedAt,
				CompleteDateTime = item.CompletedAt.HasValue ? ToUtc(item.CompletedAt.Value) : null,
				ReceivedByUserId = userId,
				ModifiedByDeviceId = deviceId,
			};

			ApplyHeader(weighing, item);

			foreach (var pass in item.Passes)
			{
				weighing.Passes.Add(MapPass(pass, weighing.WeighingId));
			}

			Renumber(weighing.Passes);

			weighing.ServerVersion = await NextVersion();

			_context.Weighings.Add(weighing);
			await _context.SaveChangesAsync();

			return BuildResult(WeighingSyncResultStatus.Created, weighing);
		}

		if (weighing.CompanyId != companyId)
		{
			return Reject(item.WeighingId, "AccessDenied", "دسترسی به این توزین مجاز نیست");
		}

		var existingPassIds = weighing.Passes.Select(x => x.WeighingPassId).ToHashSet();
		var newPasses = item.Passes.Where(x => !existingPassIds.Contains(x.PassId)).ToList();

		// ---------- قفل (نهایی / لغو) ----------
		if (weighing.Status != WeighingStatus.Open)
		{
			if (item.Status == weighing.Status && newPasses.Count == 0)
			{
				return BuildResult(WeighingSyncResultStatus.Unchanged, weighing);
			}

			return BuildResult(WeighingSyncResultStatus.Rejected, weighing,
				"StatusLocked", "این توزین قبلاً نهایی یا لغو شده است");
		}

		// ---------- توزین باز: ادغام ----------
		// اطلاعات سطح توزین و ویرایش وزن‌گیری‌های موجود: آخرین UpdatedAt برنده است
		if (itemUpdatedAt > weighing.ClientUpdateDateTime)
		{
			ApplyHeader(weighing, item);

			foreach (var incoming in item.Passes.Where(x => existingPassIds.Contains(x.PassId)))
			{
				var pass = weighing.Passes.First(x => x.WeighingPassId == incoming.PassId);

				pass.Kind = incoming.Kind;
				pass.WeightKg = Math.Round(incoming.WeightKg, 3);
				pass.CargoTypeId = incoming.CargoTypeId;
				pass.CargoTypeText = incoming.CargoTypeText?.Trim();
				pass.IsManual = incoming.IsManual;
				pass.RawData = incoming.RawData;
				pass.HasImage = pass.HasImage || incoming.HasImage;
			}
		}

		// وزن‌گیری‌های جدید همیشه اضافه می‌شوند (Union)
		foreach (var incoming in newPasses)
		{
			var pass = MapPass(incoming, weighing.WeighingId);
			weighing.Passes.Add(pass);
			_context.Entry(pass).State = EntityState.Added;
		}

		// تغییر وضعیت
		if (item.Status != WeighingStatus.Open)
		{
			weighing.Status = item.Status;
			weighing.CompleteDateTime = item.CompletedAt.HasValue ? ToUtc(item.CompletedAt.Value) : DateTime.UtcNow;
		}

		if (!_context.ChangeTracker.HasChanges())
		{
			return BuildResult(WeighingSyncResultStatus.Unchanged, weighing);
		}

		if (newPasses.Count > 0)
		{
			Renumber(weighing.Passes);
		}

		if (itemUpdatedAt > weighing.ClientUpdateDateTime)
		{
			weighing.ClientUpdateDateTime = itemUpdatedAt;
		}

		weighing.ServerVersion = await NextVersion();
		weighing.ModifiedByDeviceId = deviceId;

		await _context.SaveChangesAsync();

		return BuildResult(WeighingSyncResultStatus.Updated, weighing);
	}

	private async Task<(string Code, string Message)?> Validate(WeighingSyncItem item, Guid companyId)
	{
		if (string.IsNullOrWhiteSpace(item.PlateP1) || string.IsNullOrWhiteSpace(item.PlateP2) ||
			string.IsNullOrWhiteSpace(item.PlateP3) || string.IsNullOrWhiteSpace(item.PlateP4))
		{
			return ("InvalidPlate", "اطلاعات پلاک ناقص است");
		}

		// Sequence فقط پیشنهاد است و سرور خودش شماره‌گذاری می‌کند
		if (item.Passes.Any(x => x.PassId == Guid.Empty || x.WeightKg <= 0) ||
			item.Passes.Select(x => x.PassId).Distinct().Count() != item.Passes.Count)
		{
			return ("InvalidPasses", "اطلاعات وزن‌گیری‌ها معتبر نیست");
		}

		if (item.VehicleTypeId.HasValue)
		{
			var vehicleTypeId = item.VehicleTypeId.Value;
			bool exists = await _context.VehicleTypes
				.AnyAsync(x => x.VehicleTypeId == vehicleTypeId && x.CompanyId == companyId);

			if (!exists)
				return ("VehicleTypeNotFound", "نوع وسیله نقلیه در سرور یافت نشد");
		}

		var cargoTypeIds = item.Passes
			.Where(x => x.CargoTypeId.HasValue)
			.Select(x => x.CargoTypeId!.Value)
			.Distinct()
			.ToList();

		if (cargoTypeIds.Count > 0)
		{
			int found = await _context.BasicDatas
				.Where(x => cargoTypeIds.Contains(x.BasicDataId) &&
							x.BasicDataType.Code == CargoTypeGroupKey &&
							(x.CompanyId == null || x.CompanyId == companyId))
				.CountAsync();

			if (found != cargoTypeIds.Count)
				return ("CargoTypeNotFound", "نوع بار یکی از وزن‌گیری‌ها در سرور یافت نشد");
		}

		var stationIds = item.Passes.Select(x => x.StationId).Distinct().ToList();

		if (stationIds.Count > 0)
		{
			int found = await _context.Stations
				.Where(x => stationIds.Contains(x.StationId) && x.CompanyId == companyId)
				.CountAsync();

			if (found != stationIds.Count)
				return ("StationNotFound", "ایستگاه یکی از وزن‌گیری‌ها در سرور یافت نشد");
		}

		return null;
	}

	private async Task<long> NextVersion()
	{
		try
		{
			var connection = _context.Database.GetDbConnection();

			await using var command = connection.CreateCommand();

			command.CommandText = "SELECT NEXT VALUE FOR [Tozin].[WeighingServerVersion]";

			if (connection.State != ConnectionState.Open)
				await connection.OpenAsync();

			var result = await command.ExecuteScalarAsync();

			return Convert.ToInt64(result);
		}
		catch (Exception ex)
		{
			throw new ApplicationException("خطا در دریافت نسخه جدید", ex);
		}
	}

	private static void ApplyHeader(Weighing weighing, WeighingSyncItem item)
	{
		weighing.PlateP1 = item.PlateP1.Trim();
		weighing.PlateP2 = item.PlateP2.Trim();
		weighing.PlateP3 = item.PlateP3.Trim();
		weighing.PlateP4 = item.PlateP4.Trim();
		weighing.PlateKey = $"{weighing.PlateP1}-{weighing.PlateP2}-{weighing.PlateP3}-{weighing.PlateP4}";
		weighing.DriverName = (item.DriverName ?? "").Trim();
		weighing.DriverPhone = (item.DriverPhone ?? "").Trim();
		weighing.CompanyName = (item.CompanyName ?? "").Trim();
		weighing.VehicleTypeId = item.VehicleTypeId;
		weighing.VehicleTypeTitle = item.VehicleTypeTitle?.Trim();
		weighing.ReceiptNumber = (item.ReceiptNumber ?? "").Trim();
		weighing.Serial = (item.Serial ?? "").Trim();
		weighing.AmountToman = item.AmountToman;
		weighing.Payment = item.Payment;
		weighing.OperatorName = (item.OperatorName ?? "").Trim();
	}

	private static WeighingPass MapPass(WeighingSyncPass pass, Guid weighingId)
	{
		return new WeighingPass()
		{
			WeighingPassId = pass.PassId,
			WeighingId = weighingId,
			Sequence = pass.Sequence,
			Kind = pass.Kind,
			WeightKg = Math.Round(pass.WeightKg, 3),
			CargoTypeId = pass.CargoTypeId,
			CargoTypeText = pass.CargoTypeText?.Trim(),
			StationId = pass.StationId,
			StationName = (pass.StationName ?? "").Trim(),
			MeasuredDateTime = ToUtc(pass.MeasuredAt),
			OperatorName = (pass.OperatorName ?? "").Trim(),
			IsManual = pass.IsManual,
			RawData = pass.RawData,
			HasImage = pass.HasImage
		};
	}

	/// <summary>
	/// سرور شماره‌ی نهایی را بر اساس (MeasuredDateTime, PassId) از ۱ تعیین می‌کند
	/// </summary>
	private static void Renumber(ICollection<WeighingPass> passes)
	{
		int sequence = 1;

		foreach (var pass in passes.OrderBy(x => x.MeasuredDateTime).ThenBy(x => x.WeighingPassId))
		{
			pass.Sequence = sequence++;
		}
	}

	private static WeighingSyncResult Reject(Guid weighingId, string code, string message)
	{
		return new WeighingSyncResult()
		{
			WeighingId = weighingId,
			Result = WeighingSyncResultStatus.Rejected,
			ErrorCode = code,
			ErrorMessage = message
		};
	}

	private static WeighingSyncResult BuildResult(WeighingSyncResultStatus status, Weighing weighing, string? errorCode = null, string? errorMessage = null)
	{
		return new WeighingSyncResult()
		{
			WeighingId = weighing.WeighingId,
			Result = status,
			ErrorCode = errorCode,
			ErrorMessage = errorMessage,
			Current = ToServerItem(weighing),
			MissingImagePassIds = weighing.Passes
				.Where(x => x.HasImage && string.IsNullOrEmpty(x.ImageAddress))
				.Select(x => x.WeighingPassId)
				.ToList()
		};
	}

	#endregion

	#region Queries

	public async ValueTask<GetWeighingChangesResponse> GetChanges(GetWeighingChangesRequest model, Guid companyId)
	{
		int pageSize = Math.Clamp(model.PageSize, 1, 500);
		long afterVersion = Math.Max(model.AfterVersion, 0);
		DateTime? createdFrom = model.CreatedFrom.HasValue ? ToUtc(model.CreatedFrom.Value) : null;

		// Statuses عمداً فیلتر نمی‌شود تا تغییر وضعیت باز -> نهایی هم دیده شود
		var rows = await _context.Weighings
			.AsNoTracking()
			.Include(x => x.Passes)
			.Where(x => x.CompanyId == companyId &&
						x.ServerVersion > afterVersion &&
						(createdFrom == null || x.RegisterDateTime >= createdFrom))
			.OrderBy(x => x.ServerVersion)
			.Take(pageSize + 1)
			.ToListAsync();

		bool hasMore = rows.Count > pageSize;
		if (hasMore)
			rows.RemoveAt(rows.Count - 1);

		var items = rows.Select(ToServerItem).ToList();

		return new GetWeighingChangesResponse()
		{
			Items = items,
			LastVersion = items.Count > 0 ? items.Max(x => x.ServerVersion) : afterVersion,
			HasMore = hasMore
		};
	}

	public async ValueTask<PaginationResponseDto<WeighingDto>> GetList(WeighingListRequestDto model, Guid companyId)
	{
		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		var query = _context.Weighings
			.AsNoTracking()
			.Where(x => x.CompanyId == companyId);

		if (!string.IsNullOrWhiteSpace(model.Filter))
		{
			var filter = model.Filter.Trim().ToLower();

			query = query.Where(x =>
				x.DriverName.ToLower().Contains(filter) ||
				x.CompanyName.ToLower().Contains(filter) ||
				x.ReceiptNumber.Contains(filter) ||
				x.Serial.Contains(filter) ||
				x.DriverPhone.Contains(filter));
		}

		if (fromDate.HasValue)
		{
			var from = ToUtc(fromDate.Value);
			query = query.Where(x => x.RegisterDateTime >= from);
		}

		if (toDate.HasValue)
		{
			var to = ToUtc(toDate.Value);
			query = query.Where(x => x.RegisterDateTime < to);
		}

		if (model.Statuses != null && model.Statuses.Count > 0)
			query = query.Where(x => model.Statuses.Contains(x.Status));

		if (model.StationId.HasValue)
		{
			var stationId = model.StationId.Value;
			query = query.Where(x => x.Passes.Any(p => p.StationId == stationId));
		}

		if (model.CargoTypeId.HasValue)
		{
			var cargoTypeId = model.CargoTypeId.Value;
			query = query.Where(x => x.Passes.Any(p => p.CargoTypeId == cargoTypeId));
		}

		if (model.VehicleTypeId.HasValue)
			query = query.Where(x => x.VehicleTypeId == model.VehicleTypeId);

		if (!string.IsNullOrWhiteSpace(model.CompanyName))
			query = query.Where(x => x.CompanyName == model.CompanyName);

		if (model.Payment.HasValue)
			query = query.Where(x => x.Payment == model.Payment);

		if (!string.IsNullOrWhiteSpace(model.PlateP1))
			query = query.Where(x => x.PlateP1 == model.PlateP1);

		if (!string.IsNullOrWhiteSpace(model.PlateP2))
			query = query.Where(x => x.PlateP2 == model.PlateP2);

		if (!string.IsNullOrWhiteSpace(model.PlateP3))
			query = query.Where(x => x.PlateP3 == model.PlateP3);

		if (!string.IsNullOrWhiteSpace(model.PlateP4))
			query = query.Where(x => x.PlateP4 == model.PlateP4);

		query = query
			.Include(x => x.Passes)
			.OrderByDescending(x => x.RegisterDateTime);

		var paginationResponse = await PaginationHelper.PaginateAsync(query, model, CancellationToken.None);

		var res = new PaginationResponseDto<WeighingDto>()
		{
			Data = paginationResponse.Data.Select(ToDto).ToList(),
			TotalCount = paginationResponse.TotalCount,
			TotalPageCount = paginationResponse.TotalPageCount
		};

		foreach (var item in res.Data)
		{
			item.CreatedAtFa = item.CreatedAt.ToPersian();
			item.UpdatedAtFa = item.CreatedAt.ToPersian();
			item.CompletedAtFa = item.CompletedAt.ToPersian();
			item.PaymentText = item.Payment.ToDisplayName();
			item.StatusText = item.Status.ToDisplayName();

			foreach (var pass in item.Passes)
			{
				pass.MeasuredAtFa = pass.MeasuredAt.ToPersian();
				pass.KindText = pass.Kind.ToDisplayName();
			}
		}

		return res;
	}

	public async ValueTask<WeighingDto?> GetById(Guid weighingId, Guid companyId)
	{
		var weighing = await _context.Weighings
			.AsNoTracking()
			.Include(x => x.Passes)
			.FirstOrDefaultAsync(x => x.WeighingId == weighingId && x.CompanyId == companyId);

		return weighing == null ? null : ToDto(weighing);
	}

	public async ValueTask<List<WeighingSummaryRow>> GetSummary(WeighingSummaryRequestDto model, Guid companyId)
	{
		// فقط توزین‌های نهایی در آمار حساب می‌شوند
		var query = _context.Weighings
			.AsNoTracking()
			.Include(x => x.Passes)
			.Where(x => x.CompanyId == companyId && x.Status == WeighingStatus.Completed);

		if (model.From.HasValue)
		{
			var from = ToUtc(model.From.Value);
			query = query.Where(x => x.RegisterDateTime >= from);
		}

		if (model.ToExclusive.HasValue)
		{
			var to = ToUtc(model.ToExclusive.Value);
			query = query.Where(x => x.RegisterDateTime < to);
		}

		if (model.StationId.HasValue)
		{
			var stationId = model.StationId.Value;
			query = query.Where(x => x.Passes.Any(p => p.StationId == stationId));
		}

		var list = await query.ToListAsync();

		var result = list
			.Select(ToDto)
			.GroupBy(x => GetSummaryKey(x, model.GroupBy))
			.Select(g => new WeighingSummaryRow()
			{
				Key = g.Key,
				WeighingCount = g.Count(),
				TotalNetKg = g.Sum(x => x.TotalNetKg),
				TotalAmountToman = g.Sum(x => x.AmountToman),
				PaidAmountToman = g.Where(x => x.Payment == PaymentState.Paid).Sum(x => x.AmountToman)
			})
			.OrderBy(x => x.Key)
			.ToList();

		return result;
	}

	private static string GetSummaryKey(WeighingDto dto, WeighingSummaryGroupBy groupBy)
	{
		const string unknown = "نامشخص";

		string key = groupBy switch
		{
			// ایران بدون ساعت تابستانی است و همیشه +3:30 است
			WeighingSummaryGroupBy.Day => dto.CreatedAt.AddHours(3.5).ToString("yyyy-MM-dd"),
			WeighingSummaryGroupBy.Station => dto.Passes.FirstOrDefault()?.StationName ?? unknown,
			WeighingSummaryGroupBy.CargoType => dto.Segments.FirstOrDefault()?.CargoText ?? unknown,
			WeighingSummaryGroupBy.VehicleType => dto.VehicleTypeTitle ?? unknown,
			WeighingSummaryGroupBy.CompanyName => dto.CompanyName,
			WeighingSummaryGroupBy.Payment => dto.Payment.ToString(),
			WeighingSummaryGroupBy.Operator => dto.OperatorName,
			_ => unknown
		};

		return string.IsNullOrWhiteSpace(key) ? unknown : key;
	}

	#endregion

	#region Receipt Numbers

	public async ValueTask<ReceiptNumberRangeDto> ReserveReceiptNumbers(int count, Guid companyId)
	{
		var sequenceName = $"ReceiptNo_{companyId:N}";      // فقط از Guid ساخته می‌شود
		var fullName = $"[Tozin].[{sequenceName}]";

		var connection = _context.Database.GetDbConnection();
		if (connection.State != ConnectionState.Open)
			await connection.OpenAsync();

		if (!await ReceiptSequenceExists(connection, fullName))
		{
			var start = await GetMaxNumericReceipt(companyId) + 1;
			await CreateReceiptSequence(connection, sequenceName, fullName, start);
		}

		await using var command = connection.CreateCommand();
		command.CommandText = """
		DECLARE @first sql_variant, @last sql_variant;
		EXEC sp_sequence_get_range
			@sequence_name = @name,
			@range_size = @count,
			@range_first_value = @first OUTPUT,
			@range_last_value = @last OUTPUT;
		SELECT CAST(@first AS bigint), CAST(@last AS bigint);
		""";
		AddParameter(command, "@name", fullName);
		AddParameter(command, "@count", count);

		await using var reader = await command.ExecuteReaderAsync();
		if (!await reader.ReadAsync())
			throw new ApplicationException("خطا در رزرو شماره قبض");

		return new ReceiptNumberRangeDto { From = reader.GetInt64(0), To = reader.GetInt64(1) };
	}

	private static async Task<bool> ReceiptSequenceExists(DbConnection connection, string fullName)
	{
		await using var command = connection.CreateCommand();
		command.CommandText = "SELECT OBJECT_ID(@name, N'SO')";
		AddParameter(command, "@name", fullName);

		var result = await command.ExecuteScalarAsync();
		return result is not null and not DBNull;
	}

	/// <summary>بزرگ‌ترین شماره‌ی قبض عددی شرکت؛ فقط یک بار (هنگام ساخت Sequence) اجرا می‌شود.</summary>
	private async Task<long> GetMaxNumericReceipt(Guid companyId)
	{
		var numbers = await _context.Weighings
			.IgnoreQueryFilters()
			.AsNoTracking()
			.Where(x => x.CompanyId == companyId && x.ReceiptNumber != "" && x.ReceiptNumber.Length <= 15)
			.Select(x => x.ReceiptNumber)
			.ToListAsync();

		return numbers
			.Where(s => s.All(char.IsAsciiDigit))
			.Select(long.Parse)
			.DefaultIfEmpty(0)
			.Max();
	}

	private static async Task CreateReceiptSequence(DbConnection connection, string sequenceName, string fullName, long start)
	{
		await using var command = connection.CreateCommand();
		command.CommandText = """
		SET XACT_ABORT ON;
		BEGIN TRAN;

		DECLARE @r int;
		EXEC @r = sp_getapplock @Resource = @lock, @LockMode = 'Exclusive',
			@LockOwner = 'Transaction', @LockTimeout = 10000;
		IF @r < 0
		BEGIN
			ROLLBACK;
			THROW 50000, N'Receipt sequence lock timeout', 1;
		END

		IF OBJECT_ID(@full, N'SO') IS NULL
		BEGIN
			DECLARE @sql nvarchar(max) =
				N'CREATE SEQUENCE ' + @full + N' AS bigint START WITH ' +
				CAST(@start AS nvarchar(30)) + N' INCREMENT BY 1 NO CACHE;';
			EXEC (@sql);
		END

		COMMIT;
		""";
		AddParameter(command, "@lock", sequenceName);
		AddParameter(command, "@full", fullName);
		AddParameter(command, "@start", start);

		await command.ExecuteNonQueryAsync();
	}

	private static void AddParameter(DbCommand command, string name, object value)
	{
		var p = command.CreateParameter();
		p.ParameterName = name;
		p.Value = value;
		command.Parameters.Add(p);
	}

	#endregion

	#region Mapping

	private static DateTime ToUtc(DateTime value)
	{
		return value.Kind switch
		{
			DateTimeKind.Utc => value,
			DateTimeKind.Local => value.ToUniversalTime(),
			_ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
		};
	}

	private static DateTime FromDb(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

	private static T Map<T>(Weighing w) where T : WeighingSyncItem, new()
	{
		return new T()
		{
			WeighingId = w.WeighingId,
			Status = w.Status,
			PlateP1 = w.PlateP1,
			PlateP2 = w.PlateP2,
			PlateP3 = w.PlateP3,
			PlateP4 = w.PlateP4,
			DriverName = w.DriverName,
			DriverPhone = w.DriverPhone,
			CompanyName = w.CompanyName,
			VehicleTypeId = w.VehicleTypeId,
			VehicleTypeTitle = w.VehicleTypeTitle,
			ReceiptNumber = w.ReceiptNumber,
			Serial = w.Serial,
			AmountToman = w.AmountToman,
			Payment = w.Payment,
			OperatorName = w.OperatorName,
			CreatedAt = FromDb(w.RegisterDateTime),
			UpdatedAt = FromDb(w.ClientUpdateDateTime),
			CompletedAt = w.CompleteDateTime.HasValue ? FromDb(w.CompleteDateTime.Value) : null,
			Passes = w.Passes
				.OrderBy(p => p.Sequence)
				.Select(p => new WeighingSyncPass()
				{
					PassId = p.WeighingPassId,
					Sequence = p.Sequence,
					Kind = p.Kind,
					WeightKg = p.WeightKg,
					CargoTypeId = p.CargoTypeId,
					CargoTypeText = p.CargoTypeText,
					StationId = p.StationId,
					StationName = p.StationName,
					MeasuredAt = FromDb(p.MeasuredDateTime),
					OperatorName = p.OperatorName,
					IsManual = p.IsManual,
					RawData = p.RawData,
					HasImage = p.HasImage,
					ImageAddress = p.ImageAddress
				}).ToList()
		};
	}

	private static WeighingServerItem ToServerItem(Weighing w)
	{
		var item = Map<WeighingServerItem>(w);
		item.ServerVersion = w.ServerVersion;
		item.ModifiedByDeviceId = w.ModifiedByDeviceId;

		return item;
	}

	private static WeighingDto ToDto(Weighing w)
	{
		var dto = Map<WeighingDto>(w);

		dto.Segments = WeighingCalculator.BuildSegments(dto.Passes);
		dto.TotalNetKg = dto.Segments.Sum(x => x.NetKg);
		dto.ReceivedAt = w.InsertDateTime.HasValue
			? DateTime.SpecifyKind(w.InsertDateTime.Value, DateTimeKind.Local).ToUniversalTime()
			: null;

		return dto;
	}

	#endregion
}