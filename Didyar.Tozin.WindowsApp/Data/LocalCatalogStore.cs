using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.Stations;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;

namespace Didyar.Tozin.WindowsApp.Data;

/// <summary>نگهداری لوکال ایستگاه‌ها، انواع وسیله و تعاریف پایه (آینه‌ی داده‌های سرور + موارد ثبت‌شده‌ی آفلاین).</summary>
public interface ILocalCatalogStore
{
	// replaceAll = true یعنی «لیست کامل سرور» آمده؛ موارد قدیمی (به‌جز ثبت‌های همگام‌نشده) پاک می‌شوند.
	void SaveStations(IReadOnlyCollection<StationDto> items, bool replaceAll);
	PagedResult<StationDto> GetStations(string filter, int pageIndex, int pageSize);

	void SaveVehicleTypes(IReadOnlyCollection<VehicleTypeDto> items, bool replaceAll);
	void AddVehicleType(VehicleTypeDto item, bool isPendingSync);
	PagedResult<VehicleTypeDto> GetVehicleTypes(string filter, int pageIndex, int pageSize);

	void SaveBasicData(string groupKey, IReadOnlyCollection<BasicDataItem> items, bool replaceAll);
	void AddBasicData(string groupKey, BasicDataItem item, bool isPendingSync);
	List<BasicDataItem> GetBasicData(string groupKey);
}

public sealed class LocalCatalogStore : ILocalCatalogStore
{
	private readonly LocalDatabase _db;

	public LocalCatalogStore(LocalDatabase db) => _db = db;

	// ───────────────────────── ایستگاه‌ها ─────────────────────────

	public void SaveStations(IReadOnlyCollection<StationDto> items, bool replaceAll)
	{
		using var c = _db.Open();
		using var tx = c.BeginTransaction();

		if (replaceAll)
		{
			using var clear = c.Command("DELETE FROM Stations;", tx);
			clear.ExecuteNonQuery();
		}

		foreach (var s in items)
		{
			using var cmd = c.Command("""
				INSERT INTO Stations (StationId, Name, CameraRtsp, Description, Com, BaudRate, DataBits)
				VALUES ($id, $name, $cam, $desc, $com, $baud, $bits)
				ON CONFLICT(StationId) DO UPDATE SET
					Name = excluded.Name, CameraRtsp = excluded.CameraRtsp, Description = excluded.Description,
					Com = excluded.Com, BaudRate = excluded.BaudRate, DataBits = excluded.DataBits;
				""", tx);

			cmd.P("$id", s.StationId.ToString())
			   .P("$name", s.Name)
			   .P("$cam", s.CameraRtsp)
			   .P("$desc", s.Description)
			   .P("$com", s.Com)
			   .P("$baud", s.BaudRate)
			   .P("$bits", s.DataBits)
			   .ExecuteNonQuery();
		}

		tx.Commit();
	}

	public PagedResult<StationDto> GetStations(string filter, int pageIndex, int pageSize)
	{
		var (like, skip, take) = Paging(filter, pageIndex, pageSize);
		using var c = _db.Open();

		var total = Count(c, "Stations", "Name", like);
		var result = new PagedResult<StationDto>
		{
			TotalCount = total,
			TotalPageCount = (int)Math.Ceiling(total / (double)take)
		};

		using var cmd = c.Command("""
			SELECT StationId, Name, CameraRtsp, Description, Com, BaudRate, DataBits
			FROM Stations WHERE Name LIKE $f ORDER BY Name LIMIT $take OFFSET $skip;
			""");
		cmd.P("$f", like).P("$take", take).P("$skip", skip);

		using var r = cmd.ExecuteReader();
		while (r.Read())
		{
			result.Data.Add(new StationDto
			{
				StationId = Guid.Parse(r.GetString(0)),
				Name = r.GetString(1),
				CameraRtsp = r.IsDBNull(2) ? null : r.GetString(2),
				Description = r.IsDBNull(3) ? null : r.GetString(3),
				Com = r.IsDBNull(4) ? null : r.GetString(4),
				BaudRate = r.GetInt32(5),
				DataBits = r.GetInt32(6)
			});
		}

		return result;
	}

	// ───────────────────────── انواع وسیله ─────────────────────────

	public void SaveVehicleTypes(IReadOnlyCollection<VehicleTypeDto> items, bool replaceAll)
	{
		using var c = _db.Open();
		using var tx = c.BeginTransaction();

		if (replaceAll)
		{
			using var clear = c.Command("DELETE FROM VehicleTypes WHERE IsPendingSync = 0;", tx);
			clear.ExecuteNonQuery();
		}

		foreach (var v in items)
			UpsertVehicleType(c, tx, v, isPendingSync: false);

		tx.Commit();
	}

	public void AddVehicleType(VehicleTypeDto item, bool isPendingSync)
	{
		using var c = _db.Open();
		UpsertVehicleType(c, null, item, isPendingSync);
	}

	private static void UpsertVehicleType(
		Microsoft.Data.Sqlite.SqliteConnection c, Microsoft.Data.Sqlite.SqliteTransaction? tx,
		VehicleTypeDto v, bool isPendingSync)
	{
		using var cmd = c.Command("""
			INSERT INTO VehicleTypes (VehicleTypeId, Title, TozinPrice, TozinPriceText, IsPendingSync)
			VALUES ($id, $title, $price, $text, $pending)
			ON CONFLICT(VehicleTypeId) DO UPDATE SET
				Title = excluded.Title, TozinPrice = excluded.TozinPrice,
				TozinPriceText = excluded.TozinPriceText, IsPendingSync = excluded.IsPendingSync;
			""", tx);

		cmd.P("$id", v.VehicleTypeId.ToString())
		   .P("$title", v.Title)
		   .P("$price", v.TozinPrice)
		   .P("$text", v.TozinPriceText)
		   .P("$pending", isPendingSync ? 1 : 0)
		   .ExecuteNonQuery();
	}

	public PagedResult<VehicleTypeDto> GetVehicleTypes(string filter, int pageIndex, int pageSize)
	{
		var (like, skip, take) = Paging(filter, pageIndex, pageSize);
		using var c = _db.Open();

		var total = Count(c, "VehicleTypes", "Title", like);
		var result = new PagedResult<VehicleTypeDto>
		{
			TotalCount = total,
			TotalPageCount = (int)Math.Ceiling(total / (double)take)
		};

		using var cmd = c.Command("""
			SELECT VehicleTypeId, Title, TozinPrice, TozinPriceText
			FROM VehicleTypes WHERE Title LIKE $f ORDER BY Title LIMIT $take OFFSET $skip;
			""");
		cmd.P("$f", like).P("$take", take).P("$skip", skip);

		using var r = cmd.ExecuteReader();
		while (r.Read())
		{
			result.Data.Add(new VehicleTypeDto
			{
				VehicleTypeId = Guid.Parse(r.GetString(0)),
				Title = r.GetString(1),
				TozinPrice = r.GetInt64(2),
				TozinPriceText = r.GetString(3)
			});
		}

		return result;
	}

	// ───────────────────────── تعاریف پایه (نوع بار و ...) ─────────────────────────

	public void SaveBasicData(string groupKey, IReadOnlyCollection<BasicDataItem> items, bool replaceAll)
	{
		using var c = _db.Open();
		using var tx = c.BeginTransaction();

		if (replaceAll)
		{
			using var clear = c.Command("DELETE FROM BasicData WHERE GroupKey = $g AND IsPendingSync = 0;", tx);
			clear.P("$g", groupKey).ExecuteNonQuery();
		}

		foreach (var item in items)
			UpsertBasicData(c, tx, groupKey, item, isPendingSync: false);

		tx.Commit();
	}

	public void AddBasicData(string groupKey, BasicDataItem item, bool isPendingSync)
	{
		using var c = _db.Open();
		UpsertBasicData(c, null, groupKey, item, isPendingSync);
	}

	private static void UpsertBasicData(
		Microsoft.Data.Sqlite.SqliteConnection c, Microsoft.Data.Sqlite.SqliteTransaction? tx,
		string groupKey, BasicDataItem item, bool isPendingSync)
	{
		using var cmd = c.Command("""
			INSERT INTO BasicData (Id, GroupKey, Text, IsPendingSync)
			VALUES ($id, $g, $text, $pending)
			ON CONFLICT(Id) DO UPDATE SET
				GroupKey = excluded.GroupKey, Text = excluded.Text, IsPendingSync = excluded.IsPendingSync;
			""", tx);

		cmd.P("$id", item.Id.ToString())
		   .P("$g", groupKey)
		   .P("$text", item.Text)
		   .P("$pending", isPendingSync ? 1 : 0)
		   .ExecuteNonQuery();
	}

	public List<BasicDataItem> GetBasicData(string groupKey)
	{
		using var c = _db.Open();
		using var cmd = c.Command("SELECT Id, Text FROM BasicData WHERE GroupKey = $g ORDER BY Text;");
		cmd.P("$g", groupKey);

		var list = new List<BasicDataItem>();
		using var r = cmd.ExecuteReader();
		while (r.Read())
			list.Add(new BasicDataItem { Id = Guid.Parse(r.GetString(0)), Text = r.GetString(1) });

		return list;
	}

	// ───────────────────────── ابزارها ─────────────────────────

	private static (string Like, int Skip, int Take) Paging(string? filter, int pageIndex, int pageSize)
	{
		var take = pageSize > 0 ? pageSize : 100;
		var skip = Math.Max(0, pageIndex - 1) * take;
		return ($"%{filter?.Trim()}%", skip, take);
	}

	private static int Count(Microsoft.Data.Sqlite.SqliteConnection c, string table, string column, string like)
	{
		using var cmd = c.Command($"SELECT COUNT(*) FROM {table} WHERE {column} LIKE $f;");
		cmd.P("$f", like);
		return Convert.ToInt32(cmd.ExecuteScalar());
	}
}