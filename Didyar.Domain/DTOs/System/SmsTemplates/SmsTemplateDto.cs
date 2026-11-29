namespace Didyar.Domain.DTOs.System.SmsTemplates;

public class SmsTemplateDto
{
	public Guid SmsTemplateId { get; set; }

	public string Title { get; set; }

	public long TemplateId { get; set; }

	public string? Website { get; set; }

	public string MessageBody { get; set; }

	public List<Guid> VariableIds { get; set; } = new();

	public List<SmsTemplateVariableDto> Variables { get; set; } = new();
}