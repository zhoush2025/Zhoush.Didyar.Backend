using CommunityToolkit.Mvvm.ComponentModel;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using System.Globalization;
using System.Windows.Media;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>یک وزن‌گیری داخل جدول جزئیات؛ DeltaText اختلاف با وزن‌گیری قبلی است.</summary>
public sealed record PassLine(
	int Sequence, string KindText, bool IsLoaded, string WeightText,
	string DeltaText, Brush DeltaBrush, string TimeText,
	string StationName, string CargoText,
	string MethodText, Brush MethodBackground, Brush MethodForeground,
	Guid PassId, bool HasImage);

/// <summary>بار جابه‌جاشده بین دو وزن‌گیری متوالی.</summary>
public sealed record SegmentLine(string CargoText, string DirectionText, string KgText, bool IsLoading);

/// <summary>یک ردیف جدول توزین‌ها؛ همه‌ی متن‌ها و رنگ‌ها اینجا آماده می‌شوند تا XAML ساده بماند.</summary>
public sealed partial class WeighingListItem : ObservableObject
{
	private static readonly Brush MutedBrush = Frozen("#667085");
	private static readonly Brush GreenBrush = Frozen("#15803D");
	private static readonly Brush BlueBrush = Frozen("#2F6FA3");

	public WeighingListItem(Weighing w)
	{
		Weighing = w;

		// ───── پلاک (رنگ پلاک را خود IranianPlateControl حساب می‌کند) ─────
		PlateP1 = w.PlateP1;
		PlateP2 = w.PlateP2;
		PlateP3 = w.PlateP3;
		PlateP4 = w.PlateP4;
		PlateDisplay = w.PlateDisplay;

		// ───── وضعیت ─────
		var local = (w.Status == WeighingStatus.Completed ? w.CompletedAt ?? w.UpdatedAt : w.UpdatedAt).ToLocalTime();
		DateText = PersianDateHelper.FormatDateTime(local);

		switch (w.Status)
		{
			case WeighingStatus.Completed:
				StatusText = "نهایی";
				DateLabel = "زمان نهایی‌شدن";
				AccentBrush = Frozen("#15803D");
				BadgeBackground = Frozen("#DCFCE7");
				BadgeForeground = Frozen("#166534");
				break;
			case WeighingStatus.Cancelled:
				StatusText = "لغو شده";
				DateLabel = "زمان لغو";
				AccentBrush = Frozen("#DC2626");
				BadgeBackground = Frozen("#FEE2E2");
				BadgeForeground = Frozen("#991B1B");
				break;
			default:
				StatusText = "موقت";
				DateLabel = "آخرین ثبت";
				AccentBrush = Frozen("#F59E0B");
				BadgeBackground = Frozen("#FEF3C7");
				BadgeForeground = Frozen("#B45309");
				break;
		}

		// ───── اطلاعات متنی ─────
		DriverText = Or(w.DriverName);
		DriverPhoneText = Or(w.DriverPhone);
		CompanyText = Or(w.CompanyName);
		VehicleTypeText = Or(w.VehicleTypeTitle);
		ReceiptText = Or(w.ReceiptNumber);
		SerialText = Or(w.Serial);
		OperatorText = Or(w.OperatorName);
		CreatedText = PersianDateHelper.FormatDateTime(w.CreatedAt.ToLocalTime());
		AmountText = w.AmountToman > 0
			? $"{w.AmountToman.ToString("N0", CultureInfo.InvariantCulture)} تومان"
			: "—";

		(PaymentText, PaymentBrush) = w.Payment switch
		{
			PaymentState.Paid => ("پرداخت شده", GreenBrush),
			PaymentState.Unpaid => ("پرداخت نشده", Frozen("#DC2626")),
			_ => ("نامشخص", MutedBrush)
		};

		// ───── وزن‌ها ─────
		var passes = w.Passes.OrderBy(p => p.Sequence).ToList();
		PassCount = passes.Count;
		WeightSubText = $"{passes.Count} وزن‌گیری";

		var segments = w.GetSegments();
		if (segments.Count > 0)
		{
			WeightLabel = w.Status == WeighingStatus.Open ? "وزن بار (تاکنون)" : "وزن بار";
			WeightText = FormatKg(w.TotalNetKg);
		}
		else if (passes.Count > 0)
		{
			var only = passes[^1];
			WeightLabel = $"وزن {KindText(only.Kind)}";
			WeightText = FormatKg(only.WeightKg);
		}
		else
		{
			WeightLabel = "وزن";
			WeightText = "---";
		}

		var lines = new List<PassLine>();
		decimal? previous = null;
		foreach (var p in passes)
		{
			string deltaText;
			Brush deltaBrush;

			if (previous is null)
			{
				deltaText = "—";
				deltaBrush = MutedBrush;
			}
			else
			{
				var d = p.WeightKg - previous.Value;
				deltaText = d == 0 ? "0" : $"{(d > 0 ? "+" : "-")}{FormatKg(Math.Abs(d))}";
				deltaBrush = d > 0 ? GreenBrush : d < 0 ? BlueBrush : MutedBrush;
			}

			previous = p.WeightKg;

			lines.Add(new PassLine(
				p.Sequence,
				KindText(p.Kind),
				p.Kind == WeightKind.Loaded,
				FormatKg(p.WeightKg),
				deltaText,
				deltaBrush,
				PersianDateHelper.FormatDateTime(p.MeasuredAt.ToLocalTime()),
				Or(p.StationName),
				Or(p.CargoTypeText),
				p.IsManual ? "دستی" : "باسکول",
				p.IsManual ? Frozen("#FEF3C7") : Frozen("#E5E9EF"),
				p.IsManual ? Frozen("#B45309") : Frozen("#475467"),
				p.PassId,
				p.HasImage));
		}
		PassLines = lines;

		HasImage = lines.Any(l => l.HasImage);

		Segments = segments.Select(s => new SegmentLine(
			string.IsNullOrWhiteSpace(s.CargoText) ? "بدون نوع بار" : s.CargoText,
			s.IsLoading ? "بارگیری" : "تخلیه",
			FormatKg(s.NetKg),
			s.IsLoading)).ToList();
	}

	public Weighing Weighing { get; }

	// پلاک
	public string PlateP1 { get; }
	public string PlateP2 { get; }
	public string PlateP3 { get; }
	public string PlateP4 { get; }
	public string PlateDisplay { get; }

	// وضعیت
	public string StatusText { get; }
	public string DateLabel { get; }
	public string DateText { get; }
	public Brush AccentBrush { get; }
	public Brush BadgeBackground { get; }
	public Brush BadgeForeground { get; }

	// اطلاعات
	public string DriverText { get; }
	public string CompanyText { get; }
	public string VehicleTypeText { get; }
	public string ReceiptText { get; }
	public string SerialText { get; }
	public string OperatorText { get; }
	public string CreatedText { get; }
	public string AmountText { get; }
	public string PaymentText { get; }
	public Brush PaymentBrush { get; }

	// وزن
	public int PassCount { get; }
	public string WeightLabel { get; }
	public string WeightText { get; }
	public string WeightSubText { get; }
	public IReadOnlyList<PassLine> PassLines { get; }
	public IReadOnlyList<SegmentLine> Segments { get; }
	/// <summary>توزین موقت (باز)؛ فقط برای این حالت دکمه‌های نهایی‌کردن و لغو نشان داده می‌شوند.</summary>
	public bool IsOpen => Weighing.Status == WeighingStatus.Open;

	public bool HasSegments => Segments.Count > 0;
	public bool NoSegments => Segments.Count == 0;

	public string DriverPhoneText { get; }
	public bool HasImage { get; }

	private static string Or(string? s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();
	private static string KindText(WeightKind kind) => kind == WeightKind.Empty ? "خالی" : "پر";
	private static string FormatKg(decimal kg) => kg.ToString("#,##0.###", CultureInfo.InvariantCulture);

	private static Brush Frozen(string hex)
	{
		var brush = (Brush)new BrushConverter().ConvertFromString(hex)!;
		brush.Freeze();
		return brush;
	}
}