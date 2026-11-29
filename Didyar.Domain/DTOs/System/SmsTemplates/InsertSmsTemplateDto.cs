namespace Didyar.Domain.DTOs.System.SmsTemplates;

public class InsertSmsTemplateDto
{
	public string Title { get; set; }

	public long TemplateId { get; set; }

	public string? Website { get; set; }

	public string MessageBody { get; set; }

	public List<Guid> VariableIds { get; set; } = new();
}