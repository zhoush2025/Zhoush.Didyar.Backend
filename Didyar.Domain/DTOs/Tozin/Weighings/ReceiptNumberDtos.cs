namespace Didyar.Domain.DTOs.Tozin.Weighings;

public class ReserveReceiptNumbersRequest
{
	public int Count { get; set; }
}

public class ReceiptNumberRangeDto
{
	public long From { get; set; }
	public long To { get; set; }
}