using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;

namespace Didyar.Tozin.WindowsApp.Data;

public sealed record PendingBasicDataRow(string GroupKey, BasicDataItem Item);

/// <summary>موارد ارسال‌نشده (ثبت‌شده‌ی آفلاین) و اطلاعات جانبی همگام‌سازی.</summary>
public interface ILocalSyncStore
{
	int GetPendingCount();

	List<PendingBasicDataRow> GetPendingBasicData();
	List<VehicleTypeDto> GetPendingVehicleTypes();

	/// <summary>بعد از ارسال موفق: شناسه‌ی محلی با شناسه‌ی سرور عوض و مورد «ارسال‌شده» می‌شود.</summary>
	void ReplaceBasicDataId(Guid localId, Guid serverId);
	void ReplaceVehicleTypeId(Guid localId, Guid serverId);

	string? GetMeta(string key);
	void SetMeta(string key, string value);
}

public sealed class LocalSyncStore : ILocalSyncStore
{
	private readonly LocalDatabase _db;

	public LocalSyncStore(LocalDatabase db) => _db = db;

	public int GetPendingCount()
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			SELECT (SELECT COUNT(*) FROM BasicData WHERE IsPendingSync = 1)
			     + (SELECT COUNT(*) FROM VehicleTypes WHERE IsPendingSync = 1)
			     + (SELECT COUNT(*) FROM Weighings WHERE IsPendingSync = 1);
			""");
		return Convert.ToInt32(cmd.ExecuteScalar());
	}

	public List<PendingBasicDataRow> GetPendingBasicData()
	{
		using var c = _db.Open();
		using var cmd = c.Command("SELECT Id, GroupKey, Text FROM BasicData WHERE IsPendingSync = 1 ORDER BY rowid;");

		var list = new List<PendingBasicDataRow>();
		using var r = cmd.ExecuteReader();
		while (r.Read())
		{
			list.Add(new PendingBasicDataRow(
				r.GetString(1),
				new BasicDataItem { Id = Guid.Parse(r.GetString(0)), Text = r.GetString(2) }));
		}
		return list;
	}

	public List<VehicleTypeDto> GetPendingVehicleTypes()
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			SELECT VehicleTypeId, Title, TozinPrice, TozinPriceText
			FROM VehicleTypes WHERE IsPendingSync = 1 ORDER BY rowid;
			""");

		var list = new List<VehicleTypeDto>();
		using var r = cmd.ExecuteReader();
		while (r.Read())
		{
			list.Add(new VehicleTypeDto
			{
				VehicleTypeId = Guid.Parse(r.GetString(0)),
				Title = r.GetString(1),
				TozinPrice = r.GetInt64(2),
				TozinPriceText = r.GetString(3)
			});
		}
		return list;
	}

	public void ReplaceBasicDataId(Guid localId, Guid serverId)
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			DELETE FROM BasicData WHERE Id = $new AND Id <> $old;
			UPDATE BasicData SET Id = $new, IsPendingSync = 0 WHERE Id = $old;
			UPDATE WeighingPasses SET CargoTypeId = $new WHERE CargoTypeId = $old;
			""");
		cmd.P("$old", localId.ToString()).P("$new", serverId.ToString()).ExecuteNonQuery();
	}

	public void ReplaceVehicleTypeId(Guid localId, Guid serverId)
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			DELETE FROM VehicleTypes WHERE VehicleTypeId = $new AND VehicleTypeId <> $old;
			UPDATE VehicleTypes SET VehicleTypeId = $new, IsPendingSync = 0 WHERE VehicleTypeId = $old;
			UPDATE Weighings SET VehicleTypeId = $new WHERE VehicleTypeId = $old;
			""");
		cmd.P("$old", localId.ToString()).P("$new", serverId.ToString()).ExecuteNonQuery();
	}

	public string? GetMeta(string key)
	{
		using var c = _db.Open();
		using var cmd = c.Command("SELECT MetaValue FROM Meta WHERE MetaKey = $k;");
		return cmd.P("$k", key).ExecuteScalar() as string;
	}

	public void SetMeta(string key, string value)
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			INSERT INTO Meta (MetaKey, MetaValue) VALUES ($k, $v)
			ON CONFLICT(MetaKey) DO UPDATE SET MetaValue = excluded.MetaValue;
			""");
		cmd.P("$k", key).P("$v", value).ExecuteNonQuery();
	}
}