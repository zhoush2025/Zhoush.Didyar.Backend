using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using System.Data;
using System.Globalization;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public static class ReportDataBuilder
{
	public static DataSet Build(Weighing w)
	{
		var ds = new DataSet("Report");
		var passes = w.Passes.OrderBy(p => p.Sequence).ToList();
		var created = w.CreatedAt.ToLocalTime();
		var done = (w.CompletedAt ?? w.UpdatedAt).ToLocalTime();

		// ───── Weighing (یک ردیف) ─────
		var h = new DataTable("Weighing");
		foreach (var col in new[]
		{
			"WeighingId", "StatusText",
			"PlateP1", "PlateP2", "PlateP3", "PlateP4", "PlateDisplay",
			"DriverName", "DriverPhone", "CompanyName", "VehicleType", "ReceiptNumber", "Serial",
			"AmountToman", "AmountText", "PaymentText", "OperatorName",
			"CreatedDate", "CreatedDateTime", "CompletedDate", "CompletedDateTime", "PrintDateTime",
			"PassCount", "TotalNetKg", "TotalNetText", "FirstWeightText", "LastWeightText"
		})
			h.Columns.Add(col, typeof(string));

		var row = h.NewRow();
		row["WeighingId"] = w.WeighingId.ToString();
		row["StatusText"] = w.Status switch
		{
			WeighingStatus.Completed => "نهایی",
			WeighingStatus.Cancelled => "لغو شده",
			_ => "موقت"
		};
		row["PlateP1"] = w.PlateP1;
		row["PlateP2"] = w.PlateP2;
		row["PlateP3"] = w.PlateP3;
		row["PlateP4"] = w.PlateP4;
		row["PlateDisplay"] = w.PlateDisplay;
		row["DriverName"] = w.DriverName;
		row["DriverPhone"] = w.DriverPhone;
		row["CompanyName"] = w.CompanyName;
		row["VehicleType"] = w.VehicleTypeTitle ?? string.Empty;
		row["ReceiptNumber"] = w.ReceiptNumber;
		row["Serial"] = w.Serial;
		row["AmountToman"] = w.AmountToman.ToString(CultureInfo.InvariantCulture);
		row["AmountText"] = w.AmountToman > 0
			? $"{w.AmountToman.ToString("N0", CultureInfo.InvariantCulture)} تومان" : string.Empty;
		row["PaymentText"] = w.Payment switch
		{
			PaymentState.Paid => "پرداخت شده",
			PaymentState.Unpaid => "پرداخت نشده",
			_ => string.Empty
		};
		row["OperatorName"] = w.OperatorName;
		row["CreatedDate"] = PersianDateHelper.FormatDate(created);
		row["CreatedDateTime"] = PersianDateHelper.FormatDateTime(created);
		row["CompletedDate"] = PersianDateHelper.FormatDate(done);
		row["CompletedDateTime"] = PersianDateHelper.FormatDateTime(done);
		row["PrintDateTime"] = PersianDateHelper.FormatDateTime(DateTime.Now);
		row["PassCount"] = passes.Count.ToString(CultureInfo.InvariantCulture);
		row["TotalNetKg"] = w.TotalNetKg.ToString(CultureInfo.InvariantCulture);
		row["TotalNetText"] = Kg(w.TotalNetKg);
		row["FirstWeightText"] = passes.Count > 0 ? Kg(passes[0].WeightKg) : string.Empty;
		row["LastWeightText"] = passes.Count > 0 ? Kg(passes[^1].WeightKg) : string.Empty;
		h.Rows.Add(row);
		ds.Tables.Add(h);

		// ───── Passes (وزن‌گیری‌ها) ─────
		var p = new DataTable("Passes");
		foreach (var c in new[]
		{
			"Sequence", "Kind", "Weight", "Delta", "Time", "Station", "Cargo", "Method",
			"PreviousWeight", "PreviousWeightKg", "PreviousKind", "PreviousTime"
		})
			p.Columns.Add(c, typeof(string));

		WeighingPass? prev = null;
		foreach (var x in passes)
		{
			string delta = string.Empty;
			if (prev is not null)
			{
				var d = x.WeightKg - prev.WeightKg;
				delta = d > 0 ? $"{Kg(d)}+" : d < 0 ? $"{Kg(Math.Abs(d))}-" : "0";
			}

			p.Rows.Add(
				x.Sequence.ToString(CultureInfo.InvariantCulture),
				x.Kind == WeightKind.Empty ? "خالی" : "پر",
				Kg(x.WeightKg),
				delta,
				PersianDateHelper.FormatDateTime(x.MeasuredAt.ToLocalTime()),
				x.StationName,
				x.CargoTypeText ?? string.Empty,
				x.IsManual ? "دستی" : "باسکول",
				// وزن قبلی (برای اولین وزن‌گیری خالی است)
				prev is null ? string.Empty : Kg(prev.WeightKg),
				prev is null ? string.Empty : prev.WeightKg.ToString(CultureInfo.InvariantCulture),
				prev is null ? string.Empty : (prev.Kind == WeightKind.Empty ? "خالی" : "پر"),
				prev is null ? string.Empty : PersianDateHelper.FormatDateTime(prev.MeasuredAt.ToLocalTime()));

			prev = x;
		}
		ds.Tables.Add(p);

		// ───── Segments (بار جابه‌جاشده) ─────
		var s = new DataTable("Segments");
		foreach (var c in new[] { "Cargo", "Direction", "NetKg", "NetText" })
			s.Columns.Add(c, typeof(string));

		foreach (var x in w.GetSegments())
		{
			s.Rows.Add(
				string.IsNullOrWhiteSpace(x.CargoText) ? "بدون نوع بار" : x.CargoText,
				x.IsLoading ? "بارگیری" : "تخلیه",
				x.NetKg.ToString(CultureInfo.InvariantCulture),
				Kg(x.NetKg));
		}
		ds.Tables.Add(s);

		return ds;
	}

	/// <summary>یک توزین نمونه برای ساخت ساختار فیلدها (Data Dictionary) داخل فایل قالب.</summary>
	public static Weighing CreateSample()
	{
		var w = new Weighing
		{
			WeighingId = Guid.NewGuid(),
			Status = WeighingStatus.Completed,
			PlateP1 = "12",
			PlateP2 = "ب",
			PlateP3 = "345",
			PlateP4 = "67",
			DriverName = "نام راننده",
			DriverPhone = "09123456789",
			CompanyName = "نام شرکت",
			VehicleTypeTitle = "تریلی",
			ReceiptNumber = "1001",
			Serial = "A-25",
			AmountToman = 500000,
			Payment = PaymentState.Paid,
			OperatorName = "اپراتور",
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
			CompletedAt = DateTime.UtcNow
		};
		w.Passes.Add(new WeighingPass
		{
			Sequence = 1,
			Kind = WeightKind.Empty,
			WeightKg = 15000,
			StationName = "ایستگاه ۱",
			MeasuredAt = DateTime.UtcNow
		});
		w.Passes.Add(new WeighingPass
		{
			Sequence = 2,
			Kind = WeightKind.Loaded,
			WeightKg = 38000,
			CargoTypeText = "شن",
			StationName = "ایستگاه ۱",
			MeasuredAt = DateTime.UtcNow
		});
		return w;
	}

	private static string Kg(decimal v) => v.ToString("#,##0.###", CultureInfo.InvariantCulture);
}