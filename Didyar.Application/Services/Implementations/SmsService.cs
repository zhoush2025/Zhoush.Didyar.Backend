using Didyar.Application.Services.Interfaces;
using Didyar.Domain.DTOs.SmsIR;
using IPE.SmsIrClient;
using IPE.SmsIrClient.Models.Requests;
using Microsoft.Extensions.Options;

namespace Didyar.Application.Services.Implementations;

public class SmsService : ISmsService
{
	private readonly SmsIr _smsIr;
	private readonly SmsIrOptions _options;

	public SmsService(IOptions<SmsIrOptions> options)
	{
		_options = options.Value;
		_smsIr = new SmsIr(_options.ApiKey);
	}

	public async Task<BulkSendResult> BulkSendAsync(string message, string[] recipients, string? lineNumber = null)
	{
		try
		{
			var line = lineNumber ?? _options.LineNumber;
			var result = await _smsIr.BulkSendAsync(Convert.ToInt64(line), message, recipients);

			return new BulkSendResult(true, "ارسال موفق", result);
		}
		catch (Exception ex)
		{
			return new BulkSendResult(false, $"خطا: {ex.Message}", null);
		}
	}

	public async Task<bool> SendPlaqueDetectionEvent(string phoneNumber, string alertTitle, string gateName, string plaque, string dateTime)
	{
		try
		{
			var result = await VerifySendAsync(phoneNumber, 141148, new VerifySendParameter[] { new("ALERTTITLE", alertTitle), new("GATENAME", gateName), new("PLAQUE", plaque), new("DATETIME", dateTime) });

			if (result.IsSuccess)
			{
				return true;
			}

			return false;
		}
		catch
		{
			return false;
		}
	}

	public async Task<VerificationSendResult> VerifySendAsync(string mobile, int templateId, params VerifySendParameter[] parameters)
	{
		try
		{
			var result = await _smsIr.VerifySendAsync(mobile, templateId, parameters);
			return new VerificationSendResult(true, "ارسال پیامک موفق", result);
		}
		catch (Exception ex)
		{
			return new VerificationSendResult(false, $"خطا: {ex.Message}", null);
		}
	}
}
