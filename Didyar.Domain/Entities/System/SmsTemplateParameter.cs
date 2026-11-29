namespace Didyar.Domain.Entities.System;

public class SmsTemplateParameter
{
	public Guid SmsTemplateParameterId { get; set; }

	public Guid SmsTemplateId { get; set; }

	public Guid SmsSystemVariableId { get; set; }

	public SmsTemplate SmsTemplate { get; set; }

	public SmsSystemVariable SmsSystemVariable { get; set; }
}
