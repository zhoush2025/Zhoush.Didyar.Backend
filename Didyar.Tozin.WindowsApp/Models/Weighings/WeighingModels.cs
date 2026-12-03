using Didyar.Tozin.WindowsApp.Helpers;

namespace Didyar.Tozin.WindowsApp.Models.Weighings;

public enum WeighingStatus { Open = 0, Completed = 1, Cancelled = 2 }

public enum WeightKind { Empty = 0, Loaded = 1 }

public enum PaymentState { Unknown = 0, Paid = 1, Unpaid = 2 }

/// <summary>یک بار وزن‌گیری روی باسکول.</summary>
public sealed class WeighingPass
{
	public Guid PassId { get; set; }
	public int Sequence { get; set; }
	public WeightKind Kind { get; set; }
	public decimal WeightKg { get; set; }

	/// <summary>باری که از توزین قبلی تا این توزین جابه‌جا شده (برای اولین وزن: باری که روی خودرو است).</summary>
	public Guid? CargoTypeId { get; set; }
	public string? CargoTypeText { get; set; }

	public Guid StationId { get; set; }
	public string StationName { get; set; } = string.Empty;

	/// <summary>UTC</summary>
	public DateTime MeasuredAt { get; set; }
	public string OperatorName { get; set; } = string.Empty;
	public bool IsManual { get; set; }
	public string? RawData { get; set; }

	/// <summary>تصویر دوربین در لحظه‌ی ثبت (JPEG به‌صورت Base64). هنگام خواندن لیست پر نمی‌شود؛ از GetPassImage بخوانید.</summary>
	public string? ImageBase64 { get; set; }

	/// <summary>آیا برای این وزن‌گیری تصویر ذخیره شده است؟</summary>
	public bool HasImage { get; set; }
}

/// <summary>وزن بار بین دو وزن‌گیری متوالی.</summary>
public sealed record WeighingSegment(
	int FromSequence, int ToSequence, decimal NetKg, bool IsLoading, Guid? CargoTypeId, string? CargoText);

/// <summary>یک توزین کامل یک خودرو (شامل چند وزن‌گیری).</summary>
public sealed class Weighing
{
	public Guid WeighingId { get; set; }
	public WeighingStatus Status { get; set; }

	public string PlateKey { get; set; } = string.Empty;
	public string PlateP1 { get; set; } = string.Empty;
	public string PlateP2 { get; set; } = string.Empty;
	public string PlateP3 { get; set; } = string.Empty;
	public string PlateP4 { get; set; } = string.Empty;

	public string DriverName { get; set; } = string.Empty;
	public string DriverPhone { get; set; } = string.Empty;
	public string CompanyName { get; set; } = string.Empty;
	public Guid? VehicleTypeId { get; set; }
	public string? VehicleTypeTitle { get; set; }
	public string ReceiptNumber { get; set; } = string.Empty;
	public string Serial { get; set; } = string.Empty;
	public long AmountToman { get; set; }
	public PaymentState Payment { get; set; }
	public string OperatorName { get; set; } = string.Empty;

	/// <summary>UTC</summary>
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime? CompletedAt { get; set; }

	public List<WeighingPass> Passes { get; } = new();

	public string PlateDisplay => PlateHelper.ToDisplay(PlateP1, PlateP2, PlateP3, PlateP4);

	/// <summary>
	/// وزن‌ها به‌ترتیب زنجیره می‌شوند و بین هر دو وزن متوالی یک قطعه ساخته می‌شود.
	/// نوع بار قطعه = نوع بار وزن دوم، و اگر نداشت نوع بار وزن اول.
	/// </summary>
	public IReadOnlyList<WeighingSegment> GetSegments()
	{
		var ordered = Passes.OrderBy(p => p.Sequence).ToList();
		var segments = new List<WeighingSegment>();

		for (var i = 1; i < ordered.Count; i++)
		{
			var a = ordered[i - 1];
			var b = ordered[i];
			var delta = b.WeightKg - a.WeightKg;

			segments.Add(new WeighingSegment(
				a.Sequence, b.Sequence, Math.Abs(delta), delta > 0,
				b.CargoTypeId ?? a.CargoTypeId,
				b.CargoTypeText ?? a.CargoTypeText));
		}

		return segments;
	}

	/// <summary>جمع وزن همه‌ی قطعه‌ها.</summary>
	public decimal TotalNetKg => GetSegments().Sum(s => s.NetKg);
}