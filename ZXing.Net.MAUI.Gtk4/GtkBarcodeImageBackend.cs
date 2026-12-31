using GdkPixbuf;
using Microsoft.Maui.Graphics;
using ZXing.Common;

namespace ZXing.Net.Maui.Gtk4
{
	internal sealed partial class GtkBarcodeImageBackend : BarcodeImageBackend
	{
		const int BytesPerPixel = 4;

		public override NativePlatformImage Render(BitMatrix matrix, Color foreground, Color background)
		{
			var width = matrix.Width;
			var height = matrix.Height;
			var rowStride = checked(width * BytesPerPixel);
			var pixels = new byte[checked(rowStride * height)];
			var outputIndex = 0;

			(foreground ?? Colors.Black).ToRgba(out var fRed, out var fGreen, out var fBlue, out var fAlpha);
			(background ?? Colors.White).ToRgba(out var bRed, out var bGreen, out var bBlue, out var bAlpha);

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
			return new NativePlatformImage(Pixbuf.NewFromBytes(bytes, Colorspace.Rgb, true, 8, width, height, rowStride));
		}
	}
}
