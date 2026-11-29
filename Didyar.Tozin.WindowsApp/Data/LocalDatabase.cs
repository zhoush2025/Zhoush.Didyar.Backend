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