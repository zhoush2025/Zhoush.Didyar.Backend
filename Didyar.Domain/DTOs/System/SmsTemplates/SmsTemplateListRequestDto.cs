using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.System.SmsTemplates;

public class SmsTemplateListRequestDto : PaginationRequestDto
{
	public string? Filter { get; set; }
}