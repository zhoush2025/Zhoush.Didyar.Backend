using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Events.Alerts;

public class AlertListRequestDto : PaginationRequestDto
{
	public AlertApplicationType ApplicationType { get; set; }
}
