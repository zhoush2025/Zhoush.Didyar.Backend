namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IReceiptNumberService
{
	/// <summary>شماره‌ی قبض بعدی (بدون مصرف کردن).</summary>
	Task<string> PeekNextAsync();

	/// <summary>بعد از ثبت موفق صدا زده می‌شود؛ شماره از بلوک محلی مصرف می‌شود (تکرار بی‌خطر است).</summary>
	Task MarkUsedAsync(string receiptNumber);

	/// <summary>اگر آنلاین باشیم و شماره‌ی محلی کم باشد، بلوک جدید می‌گیرد. خطا پرتاب نمی‌کند.</summary>
	Task TopUpAsync(CancellationToken ct = default);
}