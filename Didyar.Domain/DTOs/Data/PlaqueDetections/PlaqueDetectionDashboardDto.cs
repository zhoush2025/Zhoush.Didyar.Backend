namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueDetectionDashboardDto
{
	public PlaqueDetectionDashboardSummaryDto Summary { get; set; } = new();

	public List<PlaqueDetectionHourlyDto> HourlyTraffic { get; set; } = new();

	public List<PlaqueDetectionVehicleTypeDto> VehicleTypes { get; set; } = new();

	public List<PlaqueDetectionDailyDto> DailyTraffic { get; set; } = new();

	public List<PlaqueDetectionPlaqueTypeDto> PlaqueTypes { get; set; } = new();

	public List<PlaqueDetectionGroupDto> Groups { get; set; } = new();

	public List<PlaqueDetectionGroupHourlyDto> GroupHourlyTraffic { get; set; } = new();

	public List<PlaqueDetectionHeatmapDto> Heatmap { get; set; } = new();

	public List<PlaqueDetectionTopPlateDto> TopPlates { get; set; } = new();

	public List<PlaqueDetectionGateDto> Gates { get; set; } = new();

	public List<PlaqueDetectionAlertDto> Alerts { get; set; } = new();

	public List<PlaqueDetectionProvinceDto> Provinces { get; set; } = new();
}

public class PlaqueDetectionDashboardSummaryDto
{
	public long TotalTraffic { get; set; }

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long CurrentInside { get; set; }

	public long UniqueVehicles { get; set; }

	public long UnreadablePlaques { get; set; }
}

public class PlaqueDetectionHourlyDto
{
	public string HourLabel { get; set; } = string.Empty;

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long TotalTraffic { get; set; }
}

public class PlaqueDetectionVehicleTypeDto
{
	public string VehicleTypeName { get; set; } = string.Empty;

	public long DetectionCount { get; set; }
}

public class PlaqueDetectionDailyDto
{
	public string TrafficDate { get; set; } = string.Empty;

	public string TrafficDateFa { get; set; } = string.Empty;

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long TotalTraffic { get; set; }
}

public class PlaqueDetectionPlaqueTypeDto
{
	public string PlaqueTypeName { get; set; } = string.Empty;

	public long DetectionCount { get; set; }
}

public class PlaqueDetectionGroupDto
{
	public string GroupName { get; set; } = string.Empty;

	public long VehiclesWithEntry { get; set; }

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long CurrentInside { get; set; }
}

public class PlaqueDetectionGroupHourlyDto
{
	public string GroupName { get; set; } = string.Empty;

	public string HourLabel { get; set; } = string.Empty;

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long TotalTraffic { get; set; }
}

public class PlaqueDetectionHeatmapDto
{
	public string TrafficDate { get; set; } = string.Empty;

	public string TrafficDateFa { get; set; } = string.Empty;

	public string HourLabel { get; set; } = string.Empty;

	public long TotalTraffic { get; set; }
}

public class PlaqueDetectionTopPlateDto
{
	public string PlateKey { get; set; } = string.Empty;

	public string? PlaqueText { get; set; }

	public string? P1 { get; set; }

	public string? P2 { get; set; }

	public string? P3 { get; set; }

	public string? P4 { get; set; }

	public int? VehicleType { get; set; }

	public string? PlaqueTypeName { get; set; }

	public long DetectionCount { get; set; }

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public DateTime LastDetection { get; set; }

	public string LastDetectionFa { get; set; } = string.Empty;

	public string? GroupNames { get; set; }
}

public class PlaqueDetectionGateDto
{
	public string GateName { get; set; } = string.Empty;

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long TotalTraffic { get; set; }
}

public class PlaqueDetectionAlertDto
{
	public string? AlertTitle { get; set; }

	public string? EventText { get; set; }

	public string EventDateTime { get; set; } = string.Empty;

	public string EventDateTimeFa { get; set; } = string.Empty;
}

public class PlaqueDetectionProvinceDto
{
	public Guid ProvinceId { get; set; }

	public string? ProvinceName { get; set; }

	public long EntryCount { get; set; }

	public long ExitCount { get; set; }

	public long TotalTraffic { get; set; }
}