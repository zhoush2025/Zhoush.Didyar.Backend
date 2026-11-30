using Didyar.Tozin.WindowsApp.Models.Auth;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Didyar.Tozin.WindowsApp.Data;

public sealed record RememberedLogin(string Username, string Token, string RefreshToken, UserInfo User);

public interface IRememberedLoginStore
{
	void Save(RememberedLogin login);
	RememberedLogin? Load();
	void Clear();
}

/// <summary>
/// ذخیره‌ی «مرا به خاطر بسپار» با DPAPI (فقط برای همین کاربر ویندوز قابل خواندن است).
/// مسیر: %LocalAppData%\DidyarTozin\Data\remember.bin — رمز عبور هیچ‌جا ذخیره نمی‌شود.
/// </summary>
public sealed class RememberedLoginStore : IRememberedLoginStore
{
	private static readonly string FilePath = Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"DidyarTozin", "Data", "remember.bin");

	private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("Didyar.Tozin.RememberMe.v1");

	public void Save(RememberedLogin login)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
			var json = JsonSerializer.SerializeToUtf8Bytes(login);
			var protectedBytes = ProtectedData.Protect(json, Entropy, DataProtectionScope.CurrentUser);
			File.WriteAllBytes(FilePath, protectedBytes);
		}
		catch
		{
			// ذخیره نشدن نباید ورود را خراب کند
		}
	}

	public RememberedLogin? Load()
	{
		try
		{
			if (!File.Exists(FilePath))
				return null;

			var protectedBytes = File.ReadAllBytes(FilePath);
			var json = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.CurrentUser);
			return JsonSerializer.Deserialize<RememberedLogin>(json);
		}
		catch
		{
			Clear(); // فایل خراب یا مال کاربر دیگر
			return null;
		}
	}

	public void Clear()
	{
		try { if (File.Exists(FilePath)) File.Delete(FilePath); }
		catch { /* ignore */ }
	}
}