using Didyar.Tozin.WindowsApp.Models.Printing;
using System.Diagnostics;

namespace Didyar.Tozin.WindowsApp.Data;

public interface IPrintSettingsStore
{
	PrintSettings Load();
	void Save(PrintSettings settings);
}

public sealed class PrintSettingsStore : IPrintSettingsStore
{
	private readonly LocalDatabase _db;

	public PrintSettingsStore(LocalDatabase db) => _db = db;

	public PrintSettings Load()
	{
		try
		{
			using var c = _db.Open();
			using var cmd = c.Command("SELECT PrinterName, Copies FROM PrintSettings WHERE Id = 1;");
			using var r = cmd.ExecuteReader();

			if (r.Read())
			{
				return new PrintSettings
				{
					PrinterName = r.IsDBNull(0) ? null : r.GetString(0),
					Copies = Math.Max(1, r.GetInt32(1))
				};
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[PrintSettings] load failed: {ex}");
		}

		return new PrintSettings();
	}

	public void Save(PrintSettings settings)
	{
		using var c = _db.Open();
		using var cmd = c.Command("""
			INSERT INTO PrintSettings (Id, PrinterName, Copies) VALUES (1, $printer, $copies)
			ON CONFLICT(Id) DO UPDATE SET PrinterName = excluded.PrinterName, Copies = excluded.Copies;
			""");

		cmd.P("$printer", settings.PrinterName)
		   .P("$copies", Math.Max(1, settings.Copies))
		   .ExecuteNonQuery();
	}
}