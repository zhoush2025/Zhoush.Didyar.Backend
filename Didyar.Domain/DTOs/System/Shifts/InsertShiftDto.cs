using Didyar.Domain.Entities.System;

namespace Didyar.Domain.DTOs.System.Shifts;

public class InsertShiftDto
{
	public required string Name { get; set; }

	public List<ShiftScheduleDto> Schedules { get; set; }
}
