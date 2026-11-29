using Didyar.Domain.Entities.Events;
using Microsoft.Extensions.Logging;

namespace Didyar.Domain.Entities.System;

public class SmsTemplate : BaseEntity
{
	public Guid SmsTemplateId { get; set; }

	public string Title { get; set; }

	public long TemplateId { get; set; }

	public string Website { get; set; }

	public string MessageBody { get; set; }

	public Guid CompanyId { get; set; }

	public ICollection<SmsTemplateParameter> Parameters { get; set; }
		= new List<SmsTemplateParameter>();

	public ICollection<Alert> Alerts { get; set; }
		= new List<Alert>();
}