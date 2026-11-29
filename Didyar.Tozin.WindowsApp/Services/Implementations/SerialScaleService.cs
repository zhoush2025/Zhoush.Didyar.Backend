using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Scale;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

/// <summary>
/// خواندن وزن از سریال پورت با همان روش تست‌شده‌ی نمونه‌ی WinForms: رویداد DataReceived + ReadExisting.
/// ردپای مراحل با پیشوند [Scale] در پنجره‌ی Output (Debug) ویژوال استودیو نوشته می‌شود.
/// </summary>
public sealed class SerialScaleService : IScaleService
{
	private const int OpenTimeoutMs = 8000;
	private const int NoDataWarningMs = 5000;

	private CancellationTokenSource? _cts;
	private Task _task = Task.CompletedTask;

	public event Action<ScaleReading>? WeightReceived;
	public event Action<bool, string?>? ConnectionChanged;

	public void Start(SerialPortConfig config)
	{
		Trace($"Start requested: {config.PortName} @ {config.BaudRate}, {config.DataBits} bit");

		try
		{
			LogEnvironment();
		}
		catch (Exception ex)
		{
			Trace($"env: System.IO.Ports could not be loaded: {ex}");
			ConnectionChanged?.Invoke(false, $"کتابخانه‌ی سریال پورت (System.IO.Ports) بارگذاری نشد: {ex.Message}");
			return;
		}

		Stop();

		var cts = new CancellationTokenSource();
		_cts = cts;

		var previous = _task;
		_task = Task.Run(async () =>
		{
			// صبر می‌کنیم نشست قبلی پورت را ببندد، ولی بی‌نهایت منتظر نمی‌مانیم
			try { await Task.WhenAny(previous, Task.Delay(3000)).ConfigureAwait(false); } catch { /* ignore */ }

			try
			{
				await RunAsync(config, cts.Token).ConfigureAwait(false);
			}
			catch (Exception ex)
			{
				// بدون این، خطاهای غیرمنتظره داخل Task بی‌صدا گم می‌شدند
				Trace($"FATAL: {ex}");
				if (!cts.IsCancellationRequested)
					ConnectionChanged?.Invoke(false, $"خطای داخلی در ارتباط با باسکول: {ex.GetType().Name}: {ex.Message}");
			}
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LogEnvironment()
	{
		var asm = typeof(SerialPort).Assembly;
		Trace($"env: {asm.FullName} | {asm.Location} | {RuntimeInformation.FrameworkDescription} | " +
			  $"process {RuntimeInformation.ProcessArchitecture} | {Environment.OSVersion} | ports: {AvailablePorts()}");
	}

	public void Stop()
	{
		var cts = _cts;
		_cts = null;
		cts?.Cancel();
	}

	public void Dispose() => Stop();

	private async Task RunAsync(SerialPortConfig config, CancellationToken ct)
	{
		var dataBits = config.DataBits is >= 5 and <= 8 ? config.DataBits : 8;
		var baudRate = config.BaudRate > 0 ? config.BaudRate : 9600;

		while (!ct.IsCancellationRequested)
		{
			SerialPort? port = null;
			SerialDataReceivedEventHandler? handler = null;

			try
			{
				Trace($"opening {config.PortName} @ {baudRate}, {dataBits} bit | available ports: {AvailablePorts()}");
				ConnectionChanged?.Invoke(false, $"در حال باز کردن پورت {config.PortName}…");

				var sp = new SerialPort(config.PortName, baudRate, Parity.None, dataBits, StopBits.One);
				port = sp;

				var pending = new StringBuilder();
				var sync = new object();
				var lastDataTick = Environment.TickCount64;
				var closing = false;
				var chunkCount = 0;

				handler = (_, _) =>
				{
					if (closing || ct.IsCancellationRequested)
						return;

					try
					{
						var data = sp.ReadExisting();
						if (data.Length == 0)
							return;

						Interlocked.Exchange(ref lastDataTick, Environment.TickCount64);

						if (chunkCount < 5)
						{
							chunkCount++;
							Trace($"data chunk #{chunkCount}: \"{data.Replace("\r", "\\r").Replace("\n", "\\n")}\"");
						}

						lock (sync)
						{
							Append(pending, data);
							Process(pending, ct);
						}
					}
					catch (Exception ex)
					{
						Trace($"DataReceived error: {ex.Message}");
					}
				};
				sp.DataReceived += handler;

				// Open را با مهلت زمانی انجام می‌دهیم تا اگر درایور گیر کرد، برنامه بی‌پایان منتظر نماند
				var openTask = Task.Run(sp.Open);
				var winner = await Task.WhenAny(openTask, Task.Delay(OpenTimeoutMs, ct)).ConfigureAwait(false);
				ct.ThrowIfCancellationRequested();
				if (winner != openTask)
					throw new TimeoutException($"باز کردن پورت {config.PortName} بیش از حد طول کشید.");
				await openTask.ConfigureAwait(false); // اگر Open خطا داد، همین‌جا پرتاب می‌شود

				Trace("port opened");
				if (!ct.IsCancellationRequested)
					ConnectionChanged?.Invoke(true, null);

				var warned = false;
				while (!ct.IsCancellationRequested)
				{
					await Task.Delay(500, ct).ConfigureAwait(false);

					// اگر دستگاه (مثلاً USB) جدا شده باشد، این خط خطا می‌دهد و اتصال دوباره برقرار می‌شود
					_ = sp.BytesToRead;

					var idle = Environment.TickCount64 - Interlocked.Read(ref lastDataTick);
					if (idle > NoDataWarningMs)
					{
						if (!warned)
						{
							warned = true;
							Trace("no data received");
							ConnectionChanged?.Invoke(true,
								"پورت باز است ولی داده‌ای از باسکول نمی‌رسد؛ کابل و تنظیمات پورت (baud rate) را بررسی کنید.");
						}
					}
					else
					{
						warned = false;
					}
				}

				closing = true;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex) when (!ct.IsCancellationRequested)
			{
				Trace($"error: {ex}");
				ConnectionChanged?.Invoke(false, Describe(ex, config.PortName));
			}
			finally
			{
				await CloseAsync(port, handler).ConfigureAwait(false);
			}

			try
			{
				await Task.Delay(TimeSpan.FromSeconds(3), ct).ConfigureAwait(false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}

		Trace("stopped");
	}

	/// <summary>بستن پورت در ترد پس‌زمینه با مهلت؛ چون Close روی بعضی درایورها ممکن است گیر کند.</summary>
	private static async Task CloseAsync(SerialPort? port, SerialDataReceivedEventHandler? handler)
	{
		if (port is null)
			return;

		var closeTask = Task.Run(() =>
		{
			try
			{
				if (handler is not null)
					port.DataReceived -= handler;

				if (port.IsOpen)
					port.Close();

				port.Dispose();
			}
			catch
			{
				// ignore
			}
		});

		await Task.WhenAny(closeTask, Task.Delay(2000)).ConfigureAwait(false);
	}

	private static void Append(StringBuilder pending, string data)
	{
		foreach (var c in data)
		{
			// CR، LF، STX و ETX را به یک «پایان خط» تبدیل می‌کنیم
			if (c is '\r' or '\n' or '\u0002' or '\u0003')
			{
				if (pending.Length > 0 && pending[^1] != '\n')
					pending.Append('\n');
			}
			else if (c >= ' ' && c < '\u007f')
			{
				pending.Append(c);
			}
		}
	}

	private void Process(StringBuilder pending, CancellationToken ct)
	{
		if (ct.IsCancellationRequested || pending.Length == 0)
			return;

		var text = pending.ToString();

		// الف) فریم‌های پیوسته و بدون جداکننده مثل «P- 00001P- 00001» (آخرین فریم کامل نمایش داده می‌شود)
		if (ScaleFrameParser.TryParseContinuous(text, out var weight, out var raw, out var consumed))
		{
			pending.Remove(0, consumed);
			WeightReceived?.Invoke(new ScaleReading(weight, raw));
			return;
		}

		// ب) فریم‌های خط‌به‌خط (با CR/LF)؛ آخرین خط کامل مبنا قرار می‌گیرد
		var lastNewline = text.LastIndexOf('\n');
		if (lastNewline >= 0)
		{
			var line = text[..lastNewline]
				.Split('\n', StringSplitOptions.RemoveEmptyEntries)
				.LastOrDefault()?.Trim();

			pending.Remove(0, lastNewline + 1);

			if (!string.IsNullOrEmpty(line))
				RaiseGeneric(line);

			return;
		}

		// ج) فرمت ناشناخته و بدون جداکننده: از انباشته‌شدن بی‌پایان جلوگیری می‌کنیم
		if (pending.Length > 128)
		{
			pending.Clear();
			RaiseGeneric(text.Trim());
		}
	}

	private void RaiseGeneric(string frame)
	{
		decimal? weight = ScaleFrameParser.TryParseWeight(frame, out var w) ? w : null;
		WeightReceived?.Invoke(new ScaleReading(weight, frame));
	}

	private static string Describe(Exception ex, string portName)
	{
		var title = ex switch
		{
			UnauthorizedAccessException => $"پورت {portName} توسط برنامه‌ی دیگری استفاده می‌شود.",
			FileNotFoundException or ArgumentException => $"پورت {portName} روی این سیستم پیدا نشد.",
			TimeoutException => ex.Message,
			IOException or InvalidOperationException => $"باز کردن یا ادامه‌ی ارتباط با پورت {portName} ممکن نشد.",
			_ => $"خطا در پورت {portName}."
		};

		return $"{title} ({ex.Message}) — پورت‌های موجود: {AvailablePorts()}";
	}

	private static string AvailablePorts()
	{
		try
		{
			var ports = SerialPort.GetPortNames();
			return ports.Length == 0 ? "هیچ" : string.Join(", ", ports.OrderBy(x => x));
		}
		catch
		{
			return "نامشخص";
		}
	}

	private static void Trace(string message) => ScaleLog.Write(message);
}