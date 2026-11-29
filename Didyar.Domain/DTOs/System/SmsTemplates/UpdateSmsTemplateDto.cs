namespace Didyar.Domain.DTOs.System.SmsTemplates;

public class UpdateSmsTemplateDto : InsertSmsTemplateDto
{
	public Guid SmsTemplateId { get; set; }
}
