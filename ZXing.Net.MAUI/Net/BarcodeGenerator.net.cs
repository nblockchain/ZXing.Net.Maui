using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using GdkPixbuf;

namespace ZXing.Net.Maui
{
	public static partial class BarcodeGenerator
	{
		private static partial async Task WriteImageToStreamAsync(
			NativePlatformImage image,
			Stream stream,
			BarcodeImageOptions options,
			CancellationToken cancellationToken)
		{
			ArgumentNullException.ThrowIfNull(image);
			cancellationToken.ThrowIfCancellationRequested();

			var encodedImage = options.Format switch
			{
				BarcodeImageFormat.Png => Encode(image, "png"),
				BarcodeImageFormat.Jpeg => EncodeJpeg(image),
				_ => throw new ArgumentOutOfRangeException(nameof(options), "Image format is not supported on this platform.")
			};

			await stream.WriteAsync(encodedImage, cancellationToken).ConfigureAwait(false);
		}

		static byte[] EncodeJpeg(Pixbuf image)
		{
			using var opaqueImage = FlattenOntoWhite(image);
			return Encode(opaqueImage, "jpeg");
		}

		// JPEG has no alpha channel, and some gdk-pixbuf versions refuse to encode images that have one
		static Pixbuf FlattenOntoWhite(Pixbuf image)
		{
			const int sourceBytesPerPixel = 4;
			const int targetBytesPerPixel = 3;

			var width = image.Width;
			var height = image.Height;
			var sourceStride = image.Rowstride;
			var targetStride = checked(width * targetBytesPerPixel);
			var target = new byte[checked(targetStride * height)];

			using var sourceBytes = image.ReadPixelBytes();
			var source = sourceBytes.GetRegionSpan<byte>(0, sourceBytes.GetSize());

			for (var y = 0; y < height; y++)
			{
				for (var x = 0; x < width; x++)
				{
					var pixel = source.Slice(y * sourceStride + x * sourceBytesPerPixel, sourceBytesPerPixel);
					var alpha = pixel[3];

					for (var channel = 0; channel < targetBytesPerPixel; channel++)
					{
						target[y * targetStride + x * targetBytesPerPixel + channel] =
							(byte)((pixel[channel] * alpha + byte.MaxValue * (byte.MaxValue - alpha) + 127) / byte.MaxValue);
					}
				}
			}

			using var targetBytes = GLib.Bytes.New(target);
			return Pixbuf.NewFromBytes(targetBytes, Colorspace.Rgb, false, 8, width, height, targetStride);
		}

		static byte[] Encode(Pixbuf image, string format)
		{
			using var output = Gio.MemoryOutputStream.NewResizable();

			if (!image.SaveToStreamv(output, format, null, null, null))
				throw new IOException("Failed to encode the barcode image.");

			output.Close(null);
			using var bytes = output.StealAsBytes();
			return bytes.GetRegionSpan<byte>(0, bytes.GetSize()).ToArray();
		}
	}
}
