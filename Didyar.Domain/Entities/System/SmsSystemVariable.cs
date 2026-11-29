namespace Didyar.Domain.Entities.System;

public class SmsSystemVariable
{
	public Guid SmsSystemVariableId { get; set; }

	public string VariableName { get; set; }

	public string DisplayName { get; set; }

	public string Description { get; set; }

	public ICollection<SmsTemplateParameter> Templates { get; set; }
		= new List<SmsTemplateParameter>();
}