using SkiaSharp;
using System.Drawing;
using System.IO;

namespace Didyar.Application.Utils;

public static class ImageCompressor
{
	private const int MaxBytes = 200 * 1024;
	private const int MinQuality = 45;
	private const int MaxQuality = 95;
	private const string Prefix = "data:image/jpeg;base64,";

	/// <summary>
	/// رشته Base64 (با یا بدون پیشوند data:image/...) را می‌گیرد
	/// و اگر بزرگ‌تر از 200KB بود، فشرده‌شده را به صورت Base64 برمی‌گرداند.
	/// </summary>
	public static string CompressBase64(string base64)
	{
		if (string.IsNullOrWhiteSpace(base64))
			return base64;

		// جدا کردن پیشوند (اگر وجود داشت)
		string raw = base64;
		string prefix = Prefix;

		if (base64.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
		{
			int commaIndex = base64.IndexOf(',');
			if (commaIndex >= 0)
			{
				prefix = base64[..(commaIndex + 1)]; // پیشوند اصلی ورودی
				raw = base64[(commaIndex + 1)..];
			}
		}

		byte[] input = Convert.FromBase64String(raw);

		// اگر زیر 200KB بود، تغییری نمی‌دهیم ولی پیشوند را تضمین می‌کنیم
		if (input.Length <= MaxBytes)
			return prefix + raw;

		byte[] output = Compress(input);

		// خروجی JPEG است، پس پیشوند همیشه jpeg
		return Prefix + Convert.ToBase64String(output);
	}

	public static byte[] Compress(byte[] input)
	{
		// معادل ImageOps.exif_transpose + convert("RGB")
		using var bitmap = DecodeWithOrientation(input);

		double scale = 1.0;
		while (true)
		{
			using var resized = scale == 1.0
				? null
				: bitmap.Resize(
					new SKImageInfo(
						Math.Max(1, (int)(bitmap.Width * scale)),
						Math.Max(1, (int)(bitmap.Height * scale)),
						SKColorType.Rgba8888,
						SKAlphaType.Opaque),
					new SKSamplingOptions(SKCubicResampler.Mitchell)); // نزدیک‌ترین به LANCZOS در Skia

			using var image = SKImage.FromBitmap(resized ?? bitmap);

			int lo = MinQuality, hi = MaxQuality;
			byte[]? best = null;

			// جستجوی دودویی بهترین کیفیت
			while (lo <= hi)
			{
				int mid = (lo + hi) / 2;
				byte[] data = Encode(image, mid);

				if (data.Length <= MaxBytes)
				{
					best = data;
					lo = mid + 1;
				}
				else
				{
					hi = mid - 1;
				}
			}

			if (best != null)
				return best;

			scale *= 0.9; // آخرین راه: کاهش جزئی ابعاد
		}
	}

	private static byte[] Encode(SKImage image, int quality)
	{
		using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality);
		return data.ToArray();
	}

	private static SKBitmap DecodeWithOrientation(byte[] input)
	{
		using var stream = new SKMemoryStream(input);
		using var codec = SKCodec.Create(stream)
			?? throw new InvalidOperationException("فرمت تصویر نامعتبر است");

		using var original = SKBitmap.Decode(codec);
		var origin = codec.EncodedOrigin;

		// ساخت bitmap نهایی RGB با پس‌زمینه سفید (برای PNG/WebP شفاف)
		var oriented = ApplyOrigin(original, origin);

		var result = new SKBitmap(oriented.Width, oriented.Height, SKColorType.Rgba8888, SKAlphaType.Opaque);
		using (var canvas = new SKCanvas(result))
		{
			canvas.Clear(SKColors.White);
			canvas.DrawBitmap(oriented, 0, 0);
		}

		oriented.Dispose();
		return result;
	}

	private static SKBitmap ApplyOrigin(SKBitmap src, SKEncodedOrigin origin)
	{
		if (origin == SKEncodedOrigin.TopLeft)
			return src.Copy();

		bool swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
						   or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;

		var dst = new SKBitmap(swap ? src.Height : src.Width, swap ? src.Width : src.Height);
		using var canvas = new SKCanvas(dst);

		switch (origin)
		{
			case SKEncodedOrigin.TopRight:
				canvas.Translate(src.Width, 0); canvas.Scale(-1, 1); break;
			case SKEncodedOrigin.BottomRight:
				canvas.Translate(src.Width, src.Height); canvas.RotateDegrees(180); break;
			case SKEncodedOrigin.BottomLeft:
				canvas.Translate(0, src.Height); canvas.Scale(1, -1); break;
			case SKEncodedOrigin.LeftTop:
				canvas.Scale(-1, 1); canvas.RotateDegrees(90); break;
			case SKEncodedOrigin.RightTop:
				canvas.Translate(src.Height, 0); canvas.RotateDegrees(90); break;
			case SKEncodedOrigin.RightBottom:
				canvas.Translate(src.Height, src.Width); canvas.Scale(-1, 1); canvas.RotateDegrees(-90); break;
			case SKEncodedOrigin.LeftBottom:
				canvas.Translate(0, src.Width); canvas.RotateDegrees(-90); break;
		}

		canvas.DrawBitmap(src, 0, 0);
		return dst;
	}
}
