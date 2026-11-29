using System.Diagnostics;
using System.IO;

namespace Didyar.Tozin.WindowsApp.Helpers;

/// <summary>
/// لاگ ساده‌ی ارتباط با باسکول برای عیب‌یابی روی سیستم‌هایی که نمی‌شود دیباگ کرد.
/// مسیر فایل: %LocalAppData%\DidyarTozin\Logs\scale-yyyyMMdd.log
/// </summary>
public static class ScaleLog
{
	private static readonly object Sync = new();

	public static string FilePath { get; } = Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"DidyarTozin", "Logs", $"scale-{DateTime.Now:yyyyMMdd}.log");

	public static void Write(string message)
	{
		Debug.WriteLine($"[Scale] {message}");

		try
		{
			lock (Sync)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
				File.AppendAllText(FilePath, $"{DateTime.Now:HH:mm:ss.fff}  {message}{Environment.NewLine}");
			}
		}
		catch
		{
			// لاگ‌کردن نباید برنامه را خراب کند
		}
	}
}
