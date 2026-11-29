using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Auth;

namespace Didyar.Tozin.WindowsApp.Data;

public enum LocalLoginStatus { Success, UnknownUser, WrongPassword }

public sealed record LocalLoginAttempt(LocalLoginStatus Status, UserInfo? User);

public interface ILocalUserStore
{
	/// <summary>بعد از ورود موفق آنلاین: کاربر (با هش رمز) برای ورود آفلاین ذخیره یا به‌روز می‌شود.</summary>
	void SaveUser(string username, string password, UserInfo user);

	/// <summary>اعتبارسنجی نام کاربری و رمز در حالت آفلاین.</summary>
	LocalLoginAttempt Verify(string username, string password);
}

public sealed class LocalUserStore : ILocalUserStore
{
	private readonly LocalDatabase _db;

	public LocalUserStore(LocalDatabase db) => _db = db;

	public void SaveUser(string username, string password, UserInfo user)
	{
		var (hash, salt, iterations) = PasswordHasher.Hash(password);

		using var c = _db.Open();
		using var cmd = c.Command("""
			INSERT INTO Users (Username, PasswordHash, PasswordSalt, Iterations, FullName, Role, IsPowerUser, CompanyId, LastLoginUtc)
			VALUES ($u, $hash, $salt, $iter, $name, $role, $power, $company, $now)
			ON CONFLICT(Username) DO UPDATE SET
				PasswordHash = excluded.PasswordHash,
				PasswordSalt = excluded.PasswordSalt,
				Iterations   = excluded.Iterations,
				FullName     = excluded.FullName,
				Role         = excluded.Role,
				IsPowerUser  = excluded.IsPowerUser,
				CompanyId    = excluded.CompanyId,
				LastLoginUtc = excluded.LastLoginUtc;
			""");

		cmd.P("$u", username.Trim())
		   .P("$hash", hash)
		   .P("$salt", salt)
		   .P("$iter", iterations)
		   .P("$name", user.FullName)
		   .P("$role", user.Role)
		   .P("$power", user.IsPowerUser ? 1 : 0)
		   .P("$company", user.CompanyId.ToString())
		   .P("$now", DateTime.UtcNow.ToString("o"));

		cmd.ExecuteNonQuery();
	}

	public LocalLoginAttempt Verify(string username, string password)
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			SELECT PasswordHash, PasswordSalt, Iterations, FullName, Role, IsPowerUser, CompanyId
			FROM Users WHERE Username = $u;
			""");
		cmd.P("$u", username.Trim());

		using var r = cmd.ExecuteReader();
		if (!r.Read())
			return new LocalLoginAttempt(LocalLoginStatus.UnknownUser, null);

		var hash = r.GetFieldValue<byte[]>(0);
		var salt = r.GetFieldValue<byte[]>(1);
		var iterations = r.GetInt32(2);

		if (!PasswordHasher.Verify(password, hash, salt, iterations))
			return new LocalLoginAttempt(LocalLoginStatus.WrongPassword, null);

		var user = new UserInfo
		{
			FullName = r.GetString(3),
			Role = r.GetString(4),
			IsPowerUser = r.GetInt32(5) == 1,
			CompanyId = Guid.TryParse(r.GetString(6), out var companyId) ? companyId : Guid.Empty
		};

		return new LocalLoginAttempt(LocalLoginStatus.Success, user);
	}
}