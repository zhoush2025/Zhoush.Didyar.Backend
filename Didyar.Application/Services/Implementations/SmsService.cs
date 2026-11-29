using Didyar.Application.Services.Interfaces;
using Didyar.Domain.DTOs.SmsIR;
using Didyar.Domain.Entities.Module;
using IPE.SmsIrClient;
using IPE.SmsIrClient.Models.Requests;
using Microsoft.Extensions.Options;
using System.Numerics;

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

	public async Task<bool> SendOtpCode(string phoneNumber, string code)
	{
		try
		{
			var result = await VerifySendAsync(phoneNumber, 408472, new VerifySendParameter[] { new("CODE", code) });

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

	public async Task<bool> SendSoftwareDisconnect(string phoneNumber, string applicationName)
	{
		try
		{
			var result = await VerifySendAsync(phoneNumber, 136321, new VerifySendParameter[] { new("APPLICATION_NAME", applicationName) });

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
