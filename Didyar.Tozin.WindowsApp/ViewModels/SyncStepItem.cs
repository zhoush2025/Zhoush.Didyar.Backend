using CommunityToolkit.Mvvm.ComponentModel;
using Didyar.Tozin.WindowsApp.Models.Sync;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>یک ردیف از لیست مراحل در فرم همگام‌سازی.</summary>
public partial class SyncStepItem : ObservableObject
{
	private const string WaitingText = "در انتظار";

	public SyncStepItem(string title, bool isPush, Func<CancellationToken, Task<SyncOutcome>> run)
	{
		Title = title;
		IsPush = isPush;
		Run = run;
	}

	public string Title { get; }
	public bool IsPush { get; }
	public Func<CancellationToken, Task<SyncOutcome>> Run { get; }

	[ObservableProperty] private SyncStepStatus _status = SyncStepStatus.Waiting;
	[ObservableProperty] private string _message = WaitingText;

	public void Reset() => Set(SyncStepStatus.Waiting, WaitingText);

	public void Set(SyncStepStatus status, string message)
	{
		Status = status;
		Message = message;
	}
}