namespace Didyar.Tozin.WindowsApp.Models.Sync;

public enum SyncStepStatus { Waiting, Running, Done, Warning, Failed, Skipped }

/// <summary>نتیجه‌ی یک مرحله. NetworkDown یعنی ارتباط قطع است و ادامه‌ی مراحل بی‌فایده است.</summary>
public sealed record SyncOutcome(SyncStepStatus Status, string Message, bool NetworkDown = false)
{
	public static SyncOutcome Done(string message) => new(SyncStepStatus.Done, message);
	public static SyncOutcome Warning(string message) => new(SyncStepStatus.Warning, message);
	public static SyncOutcome Fail(string message) => new(SyncStepStatus.Failed, message);
	public static SyncOutcome Offline(string message) => new(SyncStepStatus.Failed, message, NetworkDown: true);
}