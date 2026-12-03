using LibVLCSharp.Shared;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Didyar.Tozin.WindowsApp.Views.Controls;

/// <summary>
/// پخش زنده‌ی RTSP. با تغییر <see cref="Source"/> استریم قبلی بسته و استریم جدید باز می‌شود.
/// در صورت قطع یا نرسیدن تصویر، هر ۵ ثانیه خودکار دوباره تلاش می‌کند.
/// </summary>
public partial class RtspPlayerControl : UserControl
{
	private static readonly object InitLock = new();
	private static LibVLC? _libVlc;

	private readonly DispatcherTimer _retryTimer = new() { Interval = TimeSpan.FromSeconds(5) };
	private readonly DispatcherTimer _watchdog = new() { Interval = TimeSpan.FromSeconds(2) };

	private RtspSession? _session;
	private WriteableBitmap? _bitmap;
	private int _frameQueued;

	public RtspPlayerControl()
	{
		InitializeComponent();

		_retryTimer.Tick += (_, _) =>
		{
			_retryTimer.Stop();
			StartSession();
		};
		_watchdog.Tick += Watchdog_Tick;

		Loaded += (_, _) =>
		{
			_watchdog.Start();
			StartSession();
		};

		Unloaded += (_, _) =>
		{
			_watchdog.Stop();
			_retryTimer.Stop();
			StopSession();
		};
	}

	// ───────────── Dependency Propertyها ─────────────

	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
		nameof(Source), typeof(string), typeof(RtspPlayerControl),
		new PropertyMetadata(null, (d, _) => ((RtspPlayerControl)d).OnSourceChanged()));

	/// <summary>آدرس RTSP دوربین.</summary>
	public string? Source
	{
		get => (string?)GetValue(SourceProperty);
		set => SetValue(SourceProperty, value);
	}

	public static readonly DependencyProperty IdleTextProperty = DependencyProperty.Register(
		nameof(IdleText), typeof(string), typeof(RtspPlayerControl),
		new PropertyMetadata(string.Empty, (d, _) => ((RtspPlayerControl)d).OnIdleTextChanged()));

	/// <summary>متنی که وقتی Source خالی است نمایش داده می‌شود.</summary>
	public string IdleText
	{
		get => (string)GetValue(IdleTextProperty);
		set => SetValue(IdleTextProperty, value);
	}

	public static readonly DependencyProperty IsPlayingProperty = DependencyProperty.Register(
		nameof(IsPlaying), typeof(bool), typeof(RtspPlayerControl), new PropertyMetadata(false));

	/// <summary>true یعنی تصویر زنده در حال دریافت است (برای OneWayToSource بایند شود).</summary>
	public bool IsPlaying
	{
		get => (bool)GetValue(IsPlayingProperty);
		set => SetValue(IsPlayingProperty, value);
	}

	private void OnSourceChanged()
	{
		if (IsLoaded)
		{
			_retryTimer.Stop();
			StartSession();
		}
	}

	private void OnIdleTextChanged()
	{
		if (IsLoaded && _session is null && !_retryTimer.IsEnabled && string.IsNullOrWhiteSpace(Source))
			ShowStatus(IdleText);
	}

	// ───────────── مدیریت نشست ─────────────

	private static LibVLC GetLibVlc()
	{
		lock (InitLock)
		{
			if (_libVlc is null)
			{
				Core.Initialize();
				_libVlc = new LibVLC(
					"--no-audio",
					"--rtsp-tcp",             // TCP پایدارتر از UDP است
					"--network-caching=300",  // تأخیر کم
					"--no-video-title-show");
			}

			return _libVlc;
		}
	}

	private void StartSession()
	{
		StopSession();

		var url = Source;
		if (string.IsNullOrWhiteSpace(url))
		{
			ShowStatus(IdleText);
			return;
		}

		ShowStatus("در حال اتصال به دوربین…", busy: true);

		RtspSession session;
		try
		{
			session = new RtspSession(GetLibVlc(), url);
		}
		catch (Exception)
		{
			ShowStatus("موتور پخش تصویر (LibVLC) بارگذاری نشد.");
			return;
		}

		session.FrameReady += OnFrameReady;
		session.Failed += OnFailed;
		_session = session;

		if (!session.Start())
			HandleFailure("شروع پخش ناموفق بود");
	}

	private void StopSession()
	{
		var session = _session;
		_session = null;

		if (session is not null)
		{
			session.FrameReady -= OnFrameReady;
			session.Failed -= OnFailed;
			session.Dispose();
		}

		IsPlaying = false;
		Video.Source = null;
		_bitmap = null;
		Interlocked.Exchange(ref _frameQueued, 0);
	}

	private void HandleFailure(string reason)
	{
		StopSession();

		if (!IsLoaded || string.IsNullOrWhiteSpace(Source))
			return;

		ShowStatus($"{reason}؛ تلاش مجدد…", busy: true);
		_retryTimer.Start();
	}

	// ───────────── رویدادهای VLC (ترد غیر UI) ─────────────

	private void OnFrameReady(RtspSession session)
	{
		// اگر UI هنوز فریم قبلی را رسم نکرده، این فریم را رد می‌کنیم
		if (Interlocked.Exchange(ref _frameQueued, 1) == 1)
			return;

		Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
		{
			Interlocked.Exchange(ref _frameQueued, 0);
			RenderFrame(session);
		}));
	}

	private void OnFailed(RtspSession session)
	{
		Dispatcher.BeginInvoke(new Action(() =>
		{
			if (ReferenceEquals(session, _session))
				HandleFailure("ارتباط با دوربین قطع شد");
		}));
	}

	// ───────────── UI ─────────────

	private void RenderFrame(RtspSession session)
	{
		if (!ReferenceEquals(session, _session) || session.Width == 0 || session.Height == 0)
			return;

		if (_bitmap is null || _bitmap.PixelWidth != session.Width || _bitmap.PixelHeight != session.Height)
		{
			_bitmap = new WriteableBitmap(
				session.Width, session.Height, 96, 96, System.Windows.Media.PixelFormats.Bgr32, null);
			Video.Source = _bitmap;
		}

		if (!session.CopyTo(_bitmap))
			return;

		if (!IsPlaying)
		{
			IsPlaying = true;
			StatusPanel.Visibility = Visibility.Collapsed;
		}
	}

	private void ShowStatus(string text, bool busy = false)
	{
		StatusText.Text = text;
		BusyBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
		StatusPanel.Visibility = Visibility.Visible;
	}

	/// <summary>اگر تصویری نرسید یا جریان قطع شد (بدون خطای صریح)، دوباره وصل می‌شویم.</summary>
	private void Watchdog_Tick(object? sender, EventArgs e)
	{
		var session = _session;
		if (session is null)
			return;

		var now = Environment.TickCount64;
		var neverGotFrame = session.LastFrameTick == 0;
		var idleMs = now - (neverGotFrame ? session.StartTick : session.LastFrameTick);

		if (idleMs > (neverGotFrame ? 15000 : 8000))
			HandleFailure(neverGotFrame ? "تصویری از دوربین دریافت نشد" : "جریان تصویر قطع شد");
	}

	/// <summary>
	/// آخرین فریم زنده را JPEG و Base64 می‌کند. اگر تصویر زنده نیست یا فریم کهنه است null.
	/// فقط روی ترد UI صدا زده شود.
	/// </summary>
	public string? CaptureJpegBase64(int quality = 80, int maxAgeMs = 3000)
	{
		var session = _session;
		var bitmap = _bitmap;

		if (!IsPlaying || session is null || bitmap is null)
			return null;

		if (Environment.TickCount64 - session.LastFrameTick > maxAgeMs)
			return null;

		try
		{
			var frame = bitmap.Clone();
			frame.Freeze();

			var encoder = new JpegBitmapEncoder { QualityLevel = Math.Clamp(quality, 30, 100) };
			encoder.Frames.Add(BitmapFrame.Create(frame));

			using var ms = new MemoryStream();
			encoder.Save(ms);
			return Convert.ToBase64String(ms.ToArray());
		}
		catch
		{
			return null; // نگرفتن عکس نباید ثبت توزین را خراب کند
		}
	}
}