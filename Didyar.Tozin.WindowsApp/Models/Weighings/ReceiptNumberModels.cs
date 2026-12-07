namespace Didyar.Tozin.WindowsApp.Models.Weighings;

public class ReserveReceiptNumbersRequest
{
	public int Count { get; set; }
}

public class ReceiptNumberRange
{
	public long From { get; set; }
	public long To { get; set; }
}