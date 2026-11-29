using System.Security.Cryptography;

namespace Didyar.Tozin.WindowsApp.Helpers;

/// <summary>هش رمز عبور با PBKDF2 برای ورود آفلاین؛ رمز خام هیچ‌جا ذخیره نمی‌شود.</summary>
public static class PasswordHasher
{
	private const int SaltSize = 16;
	private const int KeySize = 32;
	public const int DefaultIterations = 200_000;

	public static (byte[] Hash, byte[] Salt, int Iterations) Hash(string password)
	{
		var salt = RandomNumberGenerator.GetBytes(SaltSize);
		var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, DefaultIterations, HashAlgorithmName.SHA256, KeySize);
		return (hash, salt, DefaultIterations);
	}

	public static bool Verify(string password, byte[] hash, byte[] salt, int iterations)
	{
		var attempt = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, hash.Length);
		return CryptographicOperations.FixedTimeEquals(attempt, hash);
	}
}