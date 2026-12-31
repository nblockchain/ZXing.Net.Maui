using GdkPixbuf;
using Microsoft.Maui.Graphics;
using ZXing.Common;
using ZXing.Rendering;

namespace ZXing.Net.Maui
{
	internal class BarcodePixbufRenderer : IBarcodeRenderer<Pixbuf>
	{
		const int BytesPerPixel = 4;

		public Color ForegroundColor { get; set; } = Colors.Black;

		public Color BackgroundColor { get; set; } = Colors.White;

		public Pixbuf Render(BitMatrix matrix, ZXing.BarcodeFormat format, string content)
			=> Render(matrix, format, content, new EncodingOptions());

		public Pixbuf Render(BitMatrix matrix, ZXing.BarcodeFormat format, string content, EncodingOptions options)
		{
			GtkPlatform.EnsureInitialized();

			var width = matrix.Width;
			var height = matrix.Height;
			var rowStride = checked(width * BytesPerPixel);
			var pixels = new byte[checked(rowStride * height)];
			var outputIndex = 0;

			(ForegroundColor ?? Colors.Black).ToRgba(out var fRed, out var fGreen, out var fBlue, out var fAlpha);
			(BackgroundColor ?? Colors.White).ToRgba(out var bRed, out var bGreen, out var bBlue, out var bAlpha);

			for (var y = 0; y < height; y++)
			{
				for (var x = 0; x < width; x++)
				{
					var isSet = matrix[x, y];
					pixels[outputIndex++] = isSet ? fRed : bRed;
					pixels[outputIndex++] = isSet ? fGreen : bGreen;
					pixels[outputIndex++] = isSet ? fBlue : bBlue;
					pixels[outputIndex++] = isSet ? fAlpha : bAlpha;
				}
			}

			using var bytes = GLib.Bytes.New(pixels);
			return Pixbuf.NewFromBytes(bytes, Colorspace.Rgb, true, 8, width, height, rowStride);
		}
	}
}
