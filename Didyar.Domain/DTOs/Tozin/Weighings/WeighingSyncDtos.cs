using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Tozin.Weighings;

public class WeighingSyncRequest
{
	public Guid DeviceId { get; set; }

	public List<WeighingSyncItem> Items { get; set; } = new();
}

public class WeighingSyncItem
{
	public Guid WeighingId { get; set; }
	public WeighingStatus Status { get; set; }
	public string? StatusText { get; set; }

	public string PlateP1 { get; set; } = "";
	public string PlateP2 { get; set; } = "";
	public string PlateP3 { get; set; } = "";
	public string PlateP4 { get; set; } = "";

	public string DriverName { get; set; } = "";
	public string DriverPhone { get; set; } = "";
	public string CompanyName { get; set; } = "";
	public Guid? VehicleTypeId { get; set; }
	public string? VehicleTypeTitle { get; set; }
	public string ReceiptNumber { get; set; } = "";
	public string Serial { get; set; } = "";
	public long AmountToman { get; set; }
	public PaymentState Payment { get; set; }
	public string? PaymentText { get; set; }
	public string OperatorName { get; set; } = "";

	public DateTime CreatedAt { get; set; }
	public string? CreatedAtFa { get; set; }

	public DateTime UpdatedAt { get; set; }
	public string? UpdatedAtFa { get; set; }

	public DateTime? CompletedAt { get; set; }
	public string? CompletedAtFa { get; set; }

	public List<WeighingSyncPass> Passes { get; set; } = new();
}

public class WeighingSyncPass
{
	public Guid PassId { get; set; }
	public int Sequence { get; set; }
	public WeightKind Kind { get; set; }
	public string? KindText { get; set; }
	public decimal WeightKg { get; set; }
	public Guid? CargoTypeId { get; set; }
	public string? CargoTypeText { get; set; }
	public Guid StationId { get; set; }
	public string StationName { get; set; } = "";
	public DateTime MeasuredAt { get; set; }
	public string? MeasuredAtFa { get; set; }
	public string OperatorName { get; set; } = "";
	public bool IsManual { get; set; }
	public string? RawData { get; set; }
	public bool HasImage { get; set; }
	public string? ImageAddress { get; set; }
}

public class WeighingServerItem : WeighingSyncItem
{
	public long ServerVersion { get; set; }

	public Guid? ModifiedByDeviceId { get; set; }
}

public class WeighingSyncResponse
{
	public List<WeighingSyncResult> Results { get; set; } = new();
}

public class WeighingSyncResult
{
	public Guid WeighingId { get; set; }

	public WeighingSyncResultStatus Result { get; set; }

	public string? ErrorCode { get; set; }

	public string? ErrorMessage { get; set; }

	public List<Guid> MissingImagePassIds { get; set; } = new();

	public WeighingServerItem? Current { get; set; }
}

public class UploadPassImageRequest
{
	public Guid WeighingId { get; set; }
	public Guid PassId { get; set; }
	public string ImageBase64 { get; set; } = "";
	public string ContentType { get; set; } = "image/jpeg";
}