using LibVLCSharp.Shared;
using System.Runtime.InteropServices;
using System.Text;

namespace Didyar.Tozin.WindowsApp.Views.Controls;

/// <summary>
/// یک نشست پخش RTSP با LibVLC. تصویر به‌جای HWND، با callback در یک بافر حافظه (BGRA) نوشته می‌شود
/// تا داخل پنجره‌های AllowsTransparency هم بدون مشکل Airspace نمایش داده شود.
/// </summary>
internal sealed class RtspSession : IDisposable
{
	private const uint MaxWidth = 960; // بالاتر از این عرض، تصویر قبل از کپی کوچک می‌شود تا CPU کمتری مصرف شود

	private readonly MediaPlayer _player;
	private readonly Media _media;
	private readonly SemaphoreSlim _bufferLock = new(1, 1);

	// نگه‌داشتن delegateها در فیلد، تا Garbage Collector آن‌ها را جمع نکند
	private readonly MediaPlayer.LibVLCVideoFormatCb _formatCb;
	private readonly MediaPlayer.LibVLCVideoCleanupCb _cleanupCb;
	private readonly MediaPlayer.LibVLCVideoLockCb _lockCb;
	private readonly MediaPlayer.LibVLCVideoUnlockCb _unlockCb;
	private readonly MediaPlayer.LibVLCVideoDisplayCb _displayCb;

	private IntPtr _buffer = IntPtr.Zero;
	private volatile bool _disposed;

	public RtspSession(LibVLC libVlc, string url)
	{
		_media = new Media(libVlc, url, FromType.FromLocation);
		_player = new MediaPlayer(_media);

		_formatCb = OnFormat;
		_cleanupCb = OnCleanup;
		_lockCb = OnLock;
		_unlockCb = OnUnlock;
		_displayCb = OnDisplay;

		_player.SetVideoFormatCallbacks(_formatCb, _cleanupCb);
		_player.SetVideoCallbacks(_lockCb, _unlockCb, _displayCb);

		_player.EncounteredError += (_, _) => RaiseFailed();
		_player.EndReached += (_, _) => RaiseFailed();
	}

	public int Width { get; private set; }
	public int Height { get; private set; }
	public int Stride { get; private set; }

	public long StartTick { get; } = Environment.TickCount64;
	public long LastFrameTick { get; private set; }

	/// <summary>روی ترد VLC صدا زده می‌شود.</summary>
	public event Action<RtspSession>? FrameReady;

	/// <summary>خطا یا قطع شدن استریم؛ روی ترد VLC صدا زده می‌شود.</summary>
	public event Action<RtspSession>? Failed;

	public bool Start() => _player.Play();

	/// <summary>آخرین فریم را در WriteableBitmap می‌نویسد. اگر بافر در حال نوشتن بود false برمی‌گرداند (فریم رد می‌شود).</summary>
	public bool CopyTo(System.Windows.Media.Imaging.WriteableBitmap bitmap)
	{
		if (_disposed || !_bufferLock.Wait(0))
			return false;

		try
		{
			if (_buffer == IntPtr.Zero)
				return false;

			bitmap.WritePixels(
				new System.Windows.Int32Rect(0, 0, Width, Height),
				_buffer, Stride * Height, Stride);
			return true;
		}
		finally
		{
			_bufferLock.Release();
		}
	}

	// ───────────── callbackهای LibVLC (روی ترد VLC) ─────────────

	private uint OnFormat(ref IntPtr opaque, IntPtr chroma, ref uint width, ref uint height,
		ref uint pitches, ref uint lines)
	{
		var w = width;
		var h = height;

		if (w > MaxWidth)
		{
			h = (uint)((ulong)h * MaxWidth / w);
			w = MaxWidth;
		}

		w &= ~1u;
		h &= ~1u;
		if (w == 0 || h == 0)
		{
			w = 640;
			h = 360;
		}

		// RV32 = BGRA ۳۲ بیتی
		Marshal.Copy(Encoding.ASCII.GetBytes("RV32"), 0, chroma, 4);

		width = w;
		height = h;
		pitches = w * 4;
		lines = h;

		_bufferLock.Wait();
		try
		{
			if (_buffer != IntPtr.Zero)
				Marshal.FreeHGlobal(_buffer);

			Width = (int)w;
			Height = (int)h;
			Stride = (int)(w * 4);
			_buffer = Marshal.AllocHGlobal(Stride * Height);
		}
		finally
		{
			_bufferLock.Release();
		}

		return 1;
	}

	private void OnCleanup(ref IntPtr opaque)
	{
		// بافر در Dispose آزاد می‌شود
	}

	private IntPtr OnLock(IntPtr opaque, IntPtr planes)
	{
		_bufferLock.Wait();
		Marshal.WriteIntPtr(planes, _buffer);
		return IntPtr.Zero;
	}

	private void OnUnlock(IntPtr opaque, IntPtr picture, IntPtr planes)
	{
		_bufferLock.Release();
	}

	private void OnDisplay(IntPtr opaque, IntPtr picture)
	{
		if (_disposed)
			return;

		LastFrameTick = Environment.TickCount64;
		FrameReady?.Invoke(this);
	}

	private void RaiseFailed()
	{
		if (!_disposed)
			Failed?.Invoke(this);
	}

	public void Dispose()
	{
		if (_disposed)
			return;

		_disposed = true;
		FrameReady = null;
		Failed = null;

		// Stop/Dispose ممکن است کمی طول بکشد؛ ترد UI را بلاک نکنیم
		Task.Run(() =>
		{
			try { _player.Stop(); } catch { /* ignore */ }
			try { _player.Dispose(); } catch { /* ignore */ }
			try { _media.Dispose(); } catch { /* ignore */ }

			_bufferLock.Wait();
			try
			{
				if (_buffer != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(_buffer);
					_buffer = IntPtr.Zero;
				}
			}
			finally
			{
				_bufferLock.Release();
			}
		});
	}
}