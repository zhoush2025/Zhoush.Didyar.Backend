namespace Didyar.Tozin.WindowsApp.Models.Scale;

/// <summary>یک فریم دریافتی از باسکول. اگر وزن از روی فریم قابل تشخیص نباشد Weight برابر null است.</summary>
public sealed record ScaleReading(decimal? Weight, string Raw);
