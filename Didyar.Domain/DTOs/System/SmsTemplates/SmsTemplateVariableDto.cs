namespace Didyar.Domain.DTOs.System.SmsTemplates;

public class SmsTemplateVariableDto
{
	public Guid SmsSystemVariableId { get; set; }

	public string VariableName { get; set; }

	public string DisplayName { get; set; }

	public string? Description { get; set; }
}