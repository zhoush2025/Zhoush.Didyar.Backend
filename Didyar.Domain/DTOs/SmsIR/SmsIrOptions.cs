namespace Didyar.Domain.DTOs.SmsIR;

public class SmsIrOptions
{
	public string ApiKey { get; set; }
	public string LineNumber { get; set; }
}

public record BulkSendResult(bool IsSuccess, string Message, object? Data);
public record VerificationSendResult(bool IsSuccess, string Message, object? Data);
