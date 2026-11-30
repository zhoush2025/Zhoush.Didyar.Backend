namespace Didyar.Tozin.WindowsApp.Models.Weighings;

/// <summary>همه‌ی فیلترهای صفحه‌ی «توزین‌های انجام‌شده». فیلد خالی/null یعنی «بدون محدودیت».</summary>
public sealed record WeighingSearchQuery
{
	/// <summary>متن آزاد؛ با فاصله به چند کلمه شکسته می‌شود و همه‌ی کلمه‌ها باید در یکی از فیلدها باشند.</summary>
	public string? Text { get; init; }

	/// <summary>وضعیت‌های مجاز (خالی = همه).</summary>
	public IReadOnlyCollection<WeighingStatus> Statuses { get; init; } = Array.Empty<WeighingStatus>();

	/// <summary>شروع بازه (شامل)، بر اساس زمان آخرین ثبت/نهایی‌شدن.</summary>
	public DateTime? From { get; init; }

	/// <summary>پایان بازه (غیرشامل؛ یعنی ابتدای روز بعد از «تا تاریخ»).</summary>
	public DateTime? ToExclusive { get; init; }

	// پلاک: بخش‌های پر‌شده فیلتر می‌شوند (ارقام به‌صورت پیشوند، حرف به‌صورت دقیق)
	public string? PlateP1 { get; init; }
	public string? PlateP2 { get; init; }
	public string? PlateP3 { get; init; }
	public string? PlateP4 { get; init; }

	public PaymentState? Payment { get; init; }

	public int Take { get; init; } = 300;
}