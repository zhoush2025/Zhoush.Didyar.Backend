namespace Didyar.Tozin.WindowsApp.Models.Weighings;

// مدل‌های ارسال/دریافت با سرور (طبق مستندات وب‌سرویس Weighing/...)

public class WeighingSyncRequest
{
	public Guid DeviceId { get; set; }
	public List<WeighingSyncItem> Items { get; set; } = new();
}

public class WeighingSyncItem
{
	public Guid WeighingId { get; set; }
	public WeighingStatus Status { get; set; }

	public string PlateP1 { get; set; } = string.Empty;
	public string PlateP2 { get; set; } = string.Empty;
	public string PlateP3 { get; set; } = string.Empty;
	public string PlateP4 { get; set; } = string.Empty;

	public string DriverName { get; set; } = string.Empty;
	public string DriverPhone { get; set; } = string.Empty;
	public string CompanyName { get; set; } = string.Empty;
	public Guid? VehicleTypeId { get; set; }
	public string? VehicleTypeTitle { get; set; }
	public string ReceiptNumber { get; set; } = string.Empty;
	public string Serial { get; set; } = string.Empty;
	public long AmountToman { get; set; }
	public PaymentState Payment { get; set; }
	public string OperatorName { get; set; } = string.Empty;

	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime? CompletedAt { get; set; }

	public List<WeighingSyncPass> Passes { get; set; } = new();
}

public class WeighingSyncPass
{
	public Guid PassId { get; set; }
	public int Sequence { get; set; }
	public WeightKind Kind { get; set; }
	public decimal WeightKg { get; set; }
	public Guid? CargoTypeId { get; set; }
	public string? CargoTypeText { get; set; }
	public Guid StationId { get; set; }
	public string StationName { get; set; } = string.Empty;
	public DateTime MeasuredAt { get; set; }
	public string OperatorName { get; set; } = string.Empty;
	public bool IsManual { get; set; }
	public string? RawData { get; set; }
	public bool HasImage { get; set; }
}

/// <summary>آیتمی که از سرور می‌رسد: همان Snapshot + شماره‌ی نسخه و ایستگاه آخرین ویرایشگر.</summary>
public class WeighingServerItem : WeighingSyncItem
{
	public long ServerVersion { get; set; }
	public Guid? ModifiedByDeviceId { get; set; }
}

public enum WeighingSyncResultStatus { Created, Updated, Unchanged, Rejected }

public class WeighingSyncResult
{
	public Guid WeighingId { get; set; }
	public WeighingSyncResultStatus Result { get; set; }
	public string? ErrorCode { get; set; }
	public string? ErrorMessage { get; set; }
	public List<Guid> MissingImagePassIds { get; set; } = new();
	public WeighingServerItem? Current { get; set; }
}

public class WeighingSyncResponse
{
	public List<WeighingSyncResult> Results { get; set; } = new();
}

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

public class UploadPassImageRequest
{
	public Guid WeighingId { get; set; }
	public Guid PassId { get; set; }
	public string ImageBase64 { get; set; } = string.Empty;
	public string ContentType { get; set; } = "image/jpeg";
}