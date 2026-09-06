using System.Drawing;
using System.Drawing.Imaging;

namespace Didyar.Application.Utils;

public static class ImageHelper
{
	public static string GenerateThumbnailBase64(string base64Image, int width = 300, int height = 200)
	{
		var imageBytes = Convert.FromBase64String(base64Image);

		using var ms = new MemoryStream(imageBytes);
		using var originalImage = Image.FromStream(ms);

		using var resized = new Bitmap(width, height);
		using var graphics = Graphics.FromImage(resized);
		graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
		graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
		graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

		graphics.DrawImage(originalImage, 0, 0, width, height);

		using var resultStream = new MemoryStream();
		resized.Save(resultStream, ImageFormat.Jpeg);

		return Convert.ToBase64String(resultStream.ToArray());
	}

	public static byte[] Base64ToBytes(string base64Image)
	{
		if (string.IsNullOrWhiteSpace(base64Image))
			return Array.Empty<byte>();

		var commaIndex = base64Image.IndexOf(',');
		if (commaIndex >= 0)
			base64Image = base64Image[(commaIndex + 1)..];

		return Convert.FromBase64String(base64Image);
	}
}
