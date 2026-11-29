namespace Didyar.Domain.DTOs.System.SmsTemplates;

public class SmsTemplateListDto
{
	public Guid SmsTemplateId { get; set; }

	public string Title { get; set; }

	public long TemplateId { get; set; }

	public string? Website { get; set; }

	public int VariableCount { get; set; }
}