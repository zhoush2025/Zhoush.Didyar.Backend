using Didyar.Tozin.WindowsApp.Models.Weighings;
using System.Globalization;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>یک خودرو در نوار «خودروهای در انتظار».</summary>
public sealed class OpenWeighingItem
{
	public OpenWeighingItem(Weighing weighing)
	{
		Weighing = weighing;
		PlateDisplay = weighing.PlateDisplay;

		PlateP1 = weighing.PlateP1;
		PlateP2 = weighing.PlateP2;
		PlateP3 = weighing.PlateP3;
		PlateP4 = weighing.PlateP4;

		var last = weighing.Passes.MaxBy(p => p.Sequence);
		var lastText = last is null
			? "بدون وزن"
			: $"{last.WeightKg.ToString("#,##0.###", CultureInfo.InvariantCulture)} ({(last.Kind == WeightKind.Empty ? "خالی" : "پر")})";

		Summary = $"{weighing.Passes.Count} وزن  •  آخرین: {lastText}  •  {Elapsed(weighing.UpdatedAt)}";
	}

	public Weighing Weighing { get; }
	public string PlateDisplay { get; }
	public string PlateP1 { get; }
	public string PlateP2 { get; }
	public string PlateP3 { get; }
	public string PlateP4 { get; }
	public string Summary { get; }

	private static string Elapsed(DateTime updatedUtc)
	{
		var span = DateTime.UtcNow - updatedUtc;
		if (span.TotalMinutes < 1) return "همین الان";
		if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} دقیقه پیش";
		if (span.TotalHours < 24) return $"{(int)span.TotalHours} ساعت پیش";
		return $"{(int)span.TotalDays} روز پیش";
	}
}