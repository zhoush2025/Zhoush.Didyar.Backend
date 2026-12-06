using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Tozin.Weighings;

public class GetWeighingChangesRequest
{
	public long AfterVersion { get; set; }

	public DateTime? CreatedFrom { get; set; }

	public int PageSize { get; set; } = 200;
}

public class GetWeighingChangesResponse
{
	public List<WeighingServerItem> Items { get; set; } = new();

	public long LastVersion { get; set; }

	public bool HasMore { get; set; }
}

public class WeighingListRequestDto : PaginationRequestDto
{
	public WeighingListRequestDto()
	{
		PageSize = 50;
	}

	public string Filter { get; set; } = "";
	public required string FromDate { get; set; }
	public required string ToDate { get; set; }
	public List<WeighingStatus>? Statuses { get; set; }
	public Guid? StationId { get; set; }
	public Guid? VehicleTypeId { get; set; }
	public Guid? CargoTypeId { get; set; }
	public string? CompanyName { get; set; }
	public PaymentState? Payment { get; set; }
	public string? PlateP1 { get; set; }
	public string? PlateP2 { get; set; }
	public string? PlateP3 { get; set; }
	public string? PlateP4 { get; set; }
}

public class WeighingDto : WeighingSyncItem
{
	public decimal TotalNetKg { get; set; }

	public DateTime? ReceivedAt { get; set; }

	public List<WeighingSegmentDto> Segments { get; set; } = new();
}

public class WeighingSegmentDto
{
	public int FromSequence { get; set; }
	public int ToSequence { get; set; }
	public decimal NetKg { get; set; }
	public bool IsLoading { get; set; }
	public Guid? CargoTypeId { get; set; }
	public string? CargoText { get; set; }
}

public class WeighingSummaryRequestDto
{
	public DateTime? From { get; set; }
	public DateTime? ToExclusive { get; set; }
	public Guid? StationId { get; set; }
	public WeighingSummaryGroupBy GroupBy { get; set; }
}

public class WeighingSummaryRow
{
	public string Key { get; set; } = "";
	public int WeighingCount { get; set; }
	public decimal TotalNetKg { get; set; }
	public long TotalAmountToman { get; set; }
	public long PaidAmountToman { get; set; }
}