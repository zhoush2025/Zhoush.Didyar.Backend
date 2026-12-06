using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.IO;

namespace Didyar.Tozin.WindowsApp.Data;

/// <summary>
/// دیتابیس لوکال (SQLite). مسیر فایل: %LocalAppData%\DidyarTozin\Data\didyar.db
/// ساختار با PRAGMA user_version نسخه‌بندی می‌شود؛ برای تغییر ساختار فقط یک آیتم به Migrations اضافه کنید.
/// </summary>
public sealed class LocalDatabase
{
	public static string FilePath { get; } = Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"DidyarTozin", "Data", "didyar.db");

	private static readonly string[] Migrations =
	{
		// ───── نسخه‌ی ۱ ─────
		"""
		CREATE TABLE Users (
			Username      TEXT    NOT NULL PRIMARY KEY COLLATE NOCASE,
			PasswordHash  BLOB    NOT NULL,
			PasswordSalt  BLOB    NOT NULL,
			Iterations    INTEGER NOT NULL,
			FullName      TEXT    NOT NULL,
			Role          TEXT    NOT NULL,
			IsPowerUser   INTEGER NOT NULL,
			CompanyId     TEXT    NOT NULL,
			LastLoginUtc  TEXT    NOT NULL
		);

		CREATE TABLE Stations (
			StationId   TEXT    NOT NULL PRIMARY KEY,
			Name        TEXT    NOT NULL,
			CameraRtsp  TEXT,
			Description TEXT,
			Com         TEXT,
			BaudRate    INTEGER NOT NULL,
			DataBits    INTEGER NOT NULL
		);

		CREATE TABLE VehicleTypes (
			VehicleTypeId  TEXT    NOT NULL PRIMARY KEY,
			Title          TEXT    NOT NULL,
			TozinPrice     INTEGER NOT NULL,
			TozinPriceText TEXT    NOT NULL,
			IsPendingSync  INTEGER NOT NULL DEFAULT 0
		);

		CREATE TABLE BasicData (
			Id            TEXT    NOT NULL PRIMARY KEY,
			GroupKey      TEXT    NOT NULL,
			Text          TEXT    NOT NULL,
			IsPendingSync INTEGER NOT NULL DEFAULT 0
		);
		CREATE INDEX IX_BasicData_GroupKey ON BasicData (GroupKey);
		""",
		// ───── نسخه‌ی ۲: اطلاعات جانبی (مثلاً زمان آخرین همگام‌سازی) ─────
		"""
		CREATE TABLE Meta (
			MetaKey   TEXT NOT NULL PRIMARY KEY,
			MetaValue TEXT NOT NULL
		);
		""",
		// ───── نسخه‌ی ۳: توزین‌ها ─────
		"""
		CREATE TABLE Weighings (
			WeighingId       TEXT    NOT NULL PRIMARY KEY,
			Status           INTEGER NOT NULL,              -- 0 باز (موقت) ، 1 نهایی ، 2 لغو
			PlateKey         TEXT    NOT NULL,
			PlateP1          TEXT    NOT NULL,
			PlateP2          TEXT    NOT NULL,
			PlateP3          TEXT    NOT NULL,
			PlateP4          TEXT    NOT NULL,
			DriverName       TEXT    NOT NULL DEFAULT '',
			CompanyName      TEXT    NOT NULL DEFAULT '',
			VehicleTypeId    TEXT,
			VehicleTypeTitle TEXT,
			ReceiptNumber    TEXT    NOT NULL DEFAULT '',
			Serial           TEXT    NOT NULL DEFAULT '',
			AmountToman      INTEGER NOT NULL DEFAULT 0,
			PaymentStatus    INTEGER NOT NULL DEFAULT 0,    -- 0 نامشخص ، 1 پرداخت‌شده ، 2 پرداخت‌نشده
			OperatorName     TEXT    NOT NULL,
			CreatedAt        TEXT    NOT NULL,
			UpdatedAt        TEXT    NOT NULL,
			CompletedAt      TEXT
		);
		CREATE INDEX IX_Weighings_Plate_Status ON Weighings (PlateKey, Status);

		CREATE TABLE WeighingPasses (
			PassId        TEXT    NOT NULL PRIMARY KEY,
			WeighingId    TEXT    NOT NULL,
			Sequence      INTEGER NOT NULL,
			Kind          INTEGER NOT NULL,                 -- 0 خالی ، 1 پر
			WeightKg      TEXT    NOT NULL,
			CargoTypeId   TEXT,
			CargoTypeText TEXT,
			StationId     TEXT    NOT NULL,
			StationName   TEXT    NOT NULL,
			MeasuredAt    TEXT    NOT NULL,
			OperatorName  TEXT    NOT NULL,
			IsManual      INTEGER NOT NULL DEFAULT 0,
			RawData       TEXT
		);
		CREATE UNIQUE INDEX UX_WeighingPasses_Seq ON WeighingPasses (WeighingId, Sequence);
		""",
		// ───── نسخه‌ی ۴: تنظیمات چاپ (یک ردیف) ─────
		"""
		CREATE TABLE PrintSettings (
			Id          INTEGER NOT NULL PRIMARY KEY CHECK (Id = 1),
			PrinterName TEXT,
			Copies      INTEGER NOT NULL DEFAULT 1
		);
		"""
		,
		// ───── نسخه‌ی ۵: شماره تماس راننده + تصویر دوربین هر وزن‌گیری ─────
		"""
		ALTER TABLE Weighings ADD COLUMN DriverPhone TEXT NOT NULL DEFAULT '';
		ALTER TABLE WeighingPasses ADD COLUMN ImageBase64 TEXT;
		"""
		,
		// ───── نسخه‌ی ۶: همگام‌سازی توزین‌ها با سرور ─────
		"""
		ALTER TABLE Weighings ADD COLUMN IsPendingSync INTEGER NOT NULL DEFAULT 1;
		ALTER TABLE Weighings ADD COLUMN ServerVersion INTEGER NOT NULL DEFAULT 0;
		ALTER TABLE Weighings ADD COLUMN ModifiedByDeviceId TEXT;
		ALTER TABLE WeighingPasses ADD COLUMN ImageUploaded INTEGER NOT NULL DEFAULT 0;
		ALTER TABLE WeighingPasses ADD COLUMN RemoteHasImage INTEGER NOT NULL DEFAULT 0;
		CREATE INDEX IX_Weighings_Pending ON Weighings (IsPendingSync);
		"""
	};

	private readonly string _connectionString;

	public LocalDatabase()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

		_connectionString = new SqliteConnectionStringBuilder
		{
			DataSource = FilePath,
			Mode = SqliteOpenMode.ReadWriteCreate,
			Pooling = true,
			DefaultTimeout = 15
		}.ToString();
	}

	public SqliteConnection Open()
	{
		var connection = new SqliteConnection(_connectionString);
		connection.Open();
		return connection;
	}

	/// <summary>ساخت دیتابیس (در اولین اجرا) و اعمال تغییرات ساختار؛ هنگام شروع برنامه صدا زده می‌شود.</summary>
	public void Initialize()
	{
		using var c = Open();

		using (var wal = c.Command("PRAGMA journal_mode = WAL;"))
			wal.ExecuteScalar();

		int version;
		using (var v = c.Command("PRAGMA user_version;"))
			version = Convert.ToInt32(v.ExecuteScalar());

		for (var i = version; i < Migrations.Length; i++)
		{
			using var tx = c.BeginTransaction();

			using (var migrate = c.Command(Migrations[i], tx))
				migrate.ExecuteNonQuery();

			using (var setVersion = c.Command($"PRAGMA user_version = {i + 1};", tx))
				setVersion.ExecuteNonQuery();

			tx.Commit();
		}
	}

	// ───────── کمکی‌ها: اجرا روی ترد پس‌زمینه، بدون اینکه خطای دیتابیس برنامه را خراب کند ─────────

	/// <summary>نوشتن در دیتابیس؛ اگر خطا بدهد false برمی‌گرداند (ورود/دریافت اطلاعات نباید به‌خاطر لوکال خراب شود).</summary>
	public static Task<bool> SafeWriteAsync(Action action) => Task.Run(() =>
	{
		try
		{
			action();
			return true;
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[LocalDb] write failed: {ex}");
			return false;
		}
	});

	/// <summary>خواندن از دیتابیس؛ در صورت خطا null (یا default) برمی‌گرداند.</summary>
	public static Task<T?> SafeReadAsync<T>(Func<T> func) => Task.Run<T?>(() =>
	{
		try
		{
			return func();
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[LocalDb] read failed: {ex}");
			return default;
		}
	});
}

internal static class SqliteExtensions
{
	public static SqliteCommand Command(this SqliteConnection connection, string sql, SqliteTransaction? tx = null)
	{
		var cmd = connection.CreateCommand();
		cmd.CommandText = sql;
		cmd.Transaction = tx;
		return cmd;
	}

	public static SqliteCommand P(this SqliteCommand cmd, string name, object? value)
	{
		cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
		return cmd;
	}
}