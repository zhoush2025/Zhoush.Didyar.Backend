using Didyar.Tozin.WindowsApp.Models.Weighings;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace Didyar.Tozin.WindowsApp.Data;

public sealed record WeighingCounts(int Open, int Completed, int Cancelled);

public interface ILocalWeighingStore
{
	/// <summary>آخرین توزین باز با این پلاک (یا null).</summary>
	Weighing? FindOpenByPlate(string plateKey);

	/// <summary>همه‌ی توزین‌های باز (موقت)، جدیدترین اول.</summary>
	List<Weighing> GetOpenWeighings();

	/// <summary>
	/// یک وزن‌گیری را ثبت می‌کند. اگر header.WeighingId خالی باشد توزین جدید ساخته می‌شود؛
	/// وگرنه وزن به توزین باز موجود اضافه می‌شود. با finalize = true توزین بسته می‌شود.
	/// </summary>
	Weighing SavePass(Weighing header, WeighingPass pass, bool finalize);

	/// <summary>بستن توزین باز بدون وزن جدید.</summary>
	Weighing Finalize(Guid weighingId);

	void Cancel(Guid weighingId);

	List<Weighing> Search(WeighingSearchQuery query);
	WeighingCounts GetCounts(WeighingSearchQuery query);
}

public sealed class LocalWeighingStore : ILocalWeighingStore
{
	private const string HeaderColumns =
		"WeighingId, Status, PlateKey, PlateP1, PlateP2, PlateP3, PlateP4, DriverName, CompanyName, " +
		"VehicleTypeId, VehicleTypeTitle, ReceiptNumber, Serial, AmountToman, PaymentStatus, " +
		"OperatorName, CreatedAt, UpdatedAt, CompletedAt";

	private readonly LocalDatabase _db;

	public LocalWeighingStore(LocalDatabase db) => _db = db;

	// ───────────────────────── خواندن ─────────────────────────

	public Weighing? FindOpenByPlate(string plateKey)
	{
		using var c = _db.Open();
		using var cmd = c.Command($"""
			SELECT {HeaderColumns} FROM Weighings
			WHERE PlateKey = $k AND Status = 0 ORDER BY UpdatedAt DESC LIMIT 1;
			""");
		cmd.P("$k", plateKey);

		Weighing? weighing = null;
		using (var r = cmd.ExecuteReader())
		{
			if (r.Read())
				weighing = ReadHeader(r);
		}

		if (weighing is not null)
			LoadPasses(c, weighing);

		return weighing;
	}

	private static (List<string> Where, List<(string Name, object Value)> Params) BuildFilters(
	WeighingSearchQuery q, bool includeStatus)
	{
		var where = new List<string>();
		var ps = new List<(string, object)>();

		if (includeStatus && q.Statuses.Count > 0)
			where.Add($"Status IN ({string.Join(",", q.Statuses.Select(s => (int)s))})");

		if (q.From is { } from)
		{
			where.Add("UpdatedAt >= $from");
			ps.Add(("$from", from.ToUniversalTime().ToString("o")));
		}

		if (q.ToExclusive is { } to)
		{
			where.Add("UpdatedAt < $to");
			ps.Add(("$to", to.ToUniversalTime().ToString("o")));
		}

		if (q.Payment is { } pay)
		{
			where.Add("PaymentStatus = $pay");
			ps.Add(("$pay", (int)pay));
		}

		if (!string.IsNullOrEmpty(q.PlateP1)) { where.Add("PlateP1 LIKE $p1"); ps.Add(("$p1", q.PlateP1 + "%")); }
		if (!string.IsNullOrEmpty(q.PlateP2)) { where.Add("PlateP2 = $p2"); ps.Add(("$p2", q.PlateP2)); }
		if (!string.IsNullOrEmpty(q.PlateP3)) { where.Add("PlateP3 LIKE $p3"); ps.Add(("$p3", q.PlateP3 + "%")); }
		if (!string.IsNullOrEmpty(q.PlateP4)) { where.Add("PlateP4 LIKE $p4"); ps.Add(("$p4", q.PlateP4 + "%")); }

		var tokens = (q.Text ?? string.Empty)
			.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		for (var i = 0; i < tokens.Length; i++)
		{
			var p = $"$t{i}";
			where.Add(
				"(PlateP1 || PlateP2 || PlateP3 || PlateP4 LIKE " + p +
				" OR DriverName LIKE " + p + " OR CompanyName LIKE " + p +
				" OR VehicleTypeTitle LIKE " + p + " OR ReceiptNumber LIKE " + p +
				" OR Serial LIKE " + p + " OR OperatorName LIKE " + p +
				" OR EXISTS (SELECT 1 FROM WeighingPasses wp WHERE wp.WeighingId = Weighings.WeighingId" +
				" AND (wp.CargoTypeText LIKE " + p + " OR wp.StationName LIKE " + p + ")))");
			ps.Add((p, $"%{tokens[i]}%"));
		}

		return (where, ps);
	}

	public List<Weighing> Search(WeighingSearchQuery query)
	{
		var (where, ps) = BuildFilters(query, includeStatus: true);

		var sql = $"SELECT {HeaderColumns} FROM Weighings"
			+ (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty)
			+ " ORDER BY UpdatedAt DESC LIMIT $take;";

		using var c = _db.Open();
		using var cmd = c.Command(sql);
		foreach (var (name, value) in ps)
			cmd.P(name, value);
		cmd.P("$take", query.Take);

		var list = new List<Weighing>();
		using (var r = cmd.ExecuteReader())
		{
			while (r.Read())
				list.Add(ReadHeader(r));
		}

		foreach (var w in list)
			LoadPasses(c, w);

		return list;
	}

	/// <summary>شمارش هر وضعیت با همه‌ی فیلترهای دیگر (به‌جز خود وضعیت).</summary>
	public WeighingCounts GetCounts(WeighingSearchQuery query)
	{
		var (where, ps) = BuildFilters(query, includeStatus: false);

		var sql = "SELECT Status, COUNT(*) FROM Weighings"
			+ (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty)
			+ " GROUP BY Status;";

		using var c = _db.Open();
		using var cmd = c.Command(sql);
		foreach (var (name, value) in ps)
			cmd.P(name, value);

		int open = 0, completed = 0, cancelled = 0;
		using var r = cmd.ExecuteReader();
		while (r.Read())
		{
			var count = r.GetInt32(1);
			switch ((WeighingStatus)r.GetInt32(0))
			{
				case WeighingStatus.Open: open = count; break;
				case WeighingStatus.Completed: completed = count; break;
				case WeighingStatus.Cancelled: cancelled = count; break;
			}
		}
		return new WeighingCounts(open, completed, cancelled);
	}

	public List<Weighing> GetOpenWeighings()
	{
		using var c = _db.Open();
		using var cmd = c.Command($"SELECT {HeaderColumns} FROM Weighings WHERE Status = 0 ORDER BY UpdatedAt DESC;");

		var list = new List<Weighing>();
		using (var r = cmd.ExecuteReader())
		{
			while (r.Read())
				list.Add(ReadHeader(r));
		}

		foreach (var w in list)
			LoadPasses(c, w);

		return list;
	}

	private static Weighing Load(SqliteConnection c, Guid id)
	{
		using var cmd = c.Command($"SELECT {HeaderColumns} FROM Weighings WHERE WeighingId = $id;");
		cmd.P("$id", id.ToString());

		Weighing weighing;
		using (var r = cmd.ExecuteReader())
		{
			if (!r.Read())
				throw new InvalidOperationException("توزین پیدا نشد.");
			weighing = ReadHeader(r);
		}

		LoadPasses(c, weighing);
		return weighing;
	}

	private static void LoadPasses(SqliteConnection c, Weighing weighing)
	{
		using var cmd = c.Command("""
			SELECT PassId, Sequence, Kind, WeightKg, CargoTypeId, CargoTypeText, StationId, StationName,
			       MeasuredAt, OperatorName, IsManual, RawData
			FROM WeighingPasses WHERE WeighingId = $id ORDER BY Sequence;
			""");
		cmd.P("$id", weighing.WeighingId.ToString());

		using var r = cmd.ExecuteReader();
		while (r.Read())
		{
			weighing.Passes.Add(new WeighingPass
			{
				PassId = Guid.Parse(r.GetString(0)),
				Sequence = r.GetInt32(1),
				Kind = (WeightKind)r.GetInt32(2),
				WeightKg = decimal.Parse(r.GetString(3), CultureInfo.InvariantCulture),
				CargoTypeId = r.IsDBNull(4) ? null : Guid.Parse(r.GetString(4)),
				CargoTypeText = r.IsDBNull(5) ? null : r.GetString(5),
				StationId = Guid.Parse(r.GetString(6)),
				StationName = r.GetString(7),
				MeasuredAt = ParseDate(r.GetString(8)),
				OperatorName = r.GetString(9),
				IsManual = r.GetInt32(10) == 1,
				RawData = r.IsDBNull(11) ? null : r.GetString(11)
			});
		}
	}

	private static Weighing ReadHeader(SqliteDataReader r) => new()
	{
		WeighingId = Guid.Parse(r.GetString(0)),
		Status = (WeighingStatus)r.GetInt32(1),
		PlateKey = r.GetString(2),
		PlateP1 = r.GetString(3),
		PlateP2 = r.GetString(4),
		PlateP3 = r.GetString(5),
		PlateP4 = r.GetString(6),
		DriverName = r.GetString(7),
		CompanyName = r.GetString(8),
		VehicleTypeId = r.IsDBNull(9) ? null : Guid.Parse(r.GetString(9)),
		VehicleTypeTitle = r.IsDBNull(10) ? null : r.GetString(10),
		ReceiptNumber = r.GetString(11),
		Serial = r.GetString(12),
		AmountToman = r.GetInt64(13),
		Payment = (PaymentState)r.GetInt32(14),
		OperatorName = r.GetString(15),
		CreatedAt = ParseDate(r.GetString(16)),
		UpdatedAt = ParseDate(r.GetString(17)),
		CompletedAt = r.IsDBNull(18) ? null : ParseDate(r.GetString(18))
	};

	private static DateTime ParseDate(string value) =>
		DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

	// ───────────────────────── نوشتن ─────────────────────────

	public Weighing SavePass(Weighing header, WeighingPass pass, bool finalize)
	{
		using var c = _db.Open();
		using var tx = c.BeginTransaction();

		var now = DateTime.UtcNow.ToString("o");
		var id = header.WeighingId;
		int sequence;

		if (id == Guid.Empty)
		{
			// توزین جدید
			id = Guid.NewGuid();
			sequence = 1;

			using var insert = c.Command("""
				INSERT INTO Weighings (WeighingId, Status, PlateKey, PlateP1, PlateP2, PlateP3, PlateP4,
					DriverName, CompanyName, VehicleTypeId, VehicleTypeTitle, ReceiptNumber, Serial,
					AmountToman, PaymentStatus, OperatorName, CreatedAt, UpdatedAt)
				VALUES ($id, 0, $key, $p1, $p2, $p3, $p4,
					$driver, $company, $vtId, $vtTitle, $receipt, $serial,
					$amount, $payment, $operator, $now, $now);
				""", tx);

			insert.P("$id", id.ToString())
				  .P("$key", header.PlateKey)
				  .P("$p1", header.PlateP1).P("$p2", header.PlateP2)
				  .P("$p3", header.PlateP3).P("$p4", header.PlateP4)
				  .P("$operator", header.OperatorName)
				  .P("$now", now);
			BindTripFields(insert, header);
			insert.ExecuteNonQuery();
		}
		else
		{
			// اضافه‌شدن به توزین باز موجود
			using (var check = c.Command("SELECT Status FROM Weighings WHERE WeighingId = $id;", tx))
			{
				var status = check.P("$id", id.ToString()).ExecuteScalar();
				if (status is null || Convert.ToInt32(status) != (int)WeighingStatus.Open)
					throw new InvalidOperationException("این توزین دیگر باز نیست (نهایی یا لغو شده است).");
			}

			using (var update = c.Command("""
				UPDATE Weighings SET DriverName = $driver, CompanyName = $company,
					VehicleTypeId = $vtId, VehicleTypeTitle = $vtTitle, ReceiptNumber = $receipt, Serial = $serial,
					AmountToman = $amount, PaymentStatus = $payment, UpdatedAt = $now
				WHERE WeighingId = $id;
				""", tx))
			{
				update.P("$id", id.ToString()).P("$now", now);
				BindTripFields(update, header);
				update.ExecuteNonQuery();
			}

			using var max = c.Command("SELECT COALESCE(MAX(Sequence), 0) FROM WeighingPasses WHERE WeighingId = $id;", tx);
			sequence = Convert.ToInt32(max.P("$id", id.ToString()).ExecuteScalar()) + 1;
		}

		using (var insertPass = c.Command("""
			INSERT INTO WeighingPasses (PassId, WeighingId, Sequence, Kind, WeightKg, CargoTypeId, CargoTypeText,
				StationId, StationName, MeasuredAt, OperatorName, IsManual, RawData)
			VALUES ($pid, $id, $seq, $kind, $weight, $cargoId, $cargoText,
				$stationId, $stationName, $measured, $operator, $manual, $raw);
			""", tx))
		{
			insertPass.P("$pid", Guid.NewGuid().ToString())
					  .P("$id", id.ToString())
					  .P("$seq", sequence)
					  .P("$kind", (int)pass.Kind)
					  .P("$weight", pass.WeightKg.ToString(CultureInfo.InvariantCulture))
					  .P("$cargoId", pass.CargoTypeId?.ToString())
					  .P("$cargoText", pass.CargoTypeText)
					  .P("$stationId", pass.StationId.ToString())
					  .P("$stationName", pass.StationName)
					  .P("$measured", pass.MeasuredAt.ToUniversalTime().ToString("o"))
					  .P("$operator", pass.OperatorName)
					  .P("$manual", pass.IsManual ? 1 : 0)
					  .P("$raw", pass.RawData)
					  .ExecuteNonQuery();
		}

		if (finalize)
		{
			using var close = c.Command(
				"UPDATE Weighings SET Status = 1, CompletedAt = $now, UpdatedAt = $now WHERE WeighingId = $id;", tx);
			close.P("$id", id.ToString()).P("$now", now).ExecuteNonQuery();
		}

		tx.Commit();
		return Load(c, id);
	}

	public Weighing Finalize(Guid weighingId)
	{
		using var c = _db.Open();

		var now = DateTime.UtcNow.ToString("o");
		using (var cmd = c.Command("""
			UPDATE Weighings SET Status = 1, CompletedAt = $now, UpdatedAt = $now
			WHERE WeighingId = $id AND Status = 0;
			"""))
		{
			if (cmd.P("$id", weighingId.ToString()).P("$now", now).ExecuteNonQuery() == 0)
				throw new InvalidOperationException("این توزین دیگر باز نیست (نهایی یا لغو شده است).");
		}

		return Load(c, weighingId);
	}

	public void Cancel(Guid weighingId)
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			UPDATE Weighings SET Status = 2, UpdatedAt = $now WHERE WeighingId = $id AND Status = 0;
			""");

		if (cmd.P("$id", weighingId.ToString()).P("$now", DateTime.UtcNow.ToString("o")).ExecuteNonQuery() == 0)
			throw new InvalidOperationException("این توزین دیگر باز نیست (نهایی یا لغو شده است).");
	}

	/// <summary>فیلدهای سطح توزین که با هر وزن‌گیری ممکن است ویرایش شوند.</summary>
	private static void BindTripFields(SqliteCommand cmd, Weighing h) =>
		cmd.P("$driver", h.DriverName)
		   .P("$company", h.CompanyName)
		   .P("$vtId", h.VehicleTypeId?.ToString())
		   .P("$vtTitle", h.VehicleTypeTitle)
		   .P("$receipt", h.ReceiptNumber)
		   .P("$serial", h.Serial)
		   .P("$amount", h.AmountToman)
		   .P("$payment", (int)h.Payment);
}