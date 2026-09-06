using Didyar.Domain.DTOs.SmsIR;
using IPE.SmsIrClient.Models.Requests;

namespace Didyar.Application.Services.Interfaces;

public interface ISmsService
{
	Task<BulkSendResult> BulkSendAsync(string message, string[] recipients, string? lineNumber = null);
	Task<bool> SendPlaqueDetectionEvent(string phoneNumber, string alertTitle, string gateName, string plaque, string dateTime);
	Task<VerificationSendResult> VerifySendAsync(string mobile, int templateId, params VerifySendParameter[] parameters);
}
