namespace Didyar.Tozin.WindowsApp.Models.Scale;

/// <summary>تنظیمات پورت سریال باسکول (از اطلاعات ایستگاه). Parity = None و StopBits = One فرض شده است.</summary>
public sealed record SerialPortConfig(string PortName, int BaudRate, int DataBits);