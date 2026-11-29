using Azure.Core;
using Didyar.Application.Services.Interfaces;
using Didyar.Domain.DTOs.Bale;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Didyar.WebAPI.Controllers;

[ApiController]
[Route("api/bale")]
public class BaleController : ControllerBase
{
	private readonly IBaleService _baleService;
	private readonly IConfiguration _configuration;

	public BaleController(
		IBaleService baleService,
		IConfiguration configuration)
	{
		_baleService = baleService;
		_configuration = configuration;
	}

	[HttpPost("set-webhook")]
	public async Task<dynamic> SetWebhook()
	{
		var webhookSecret = _configuration["Bale:WebhookSecret"];
		var domain = _configuration["Bale:WebhookDomain"];

		if (string.IsNullOrWhiteSpace(webhookSecret) ||
			string.IsNullOrWhiteSpace(domain))
		{
			throw new ApplicationException("تنظیمات Webhook کامل نیست.");
		}

		var webhookUrl =
			$"{domain.TrimEnd('/')}/api/bale/webhook";

		await _baleService.SetWebhookAsync(webhookUrl);

		return "عملیات با موفقیت انجام شد";
	}

	[HttpPost("webhook")]
	public async Task<IActionResult> Webhook(
		[FromBody] BaleUpdate update)
	{
		await _baleService.HandleUpdateAsync(update);

		return Ok();
	}
}
