using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;
using ZXing.Common;
using ZXing.Net.Maui.Readers;

namespace ZXing.Net.Maui
{
	// Only the neutral target needs registration. The static image APIs also work without a MAUI host.
	internal abstract class BarcodeImageBackend
	{
		static volatile BarcodeImageBackend current;

		public static BarcodeImageBackend Current
		{
			get => current ?? throw new PlatformNotSupportedException(
				"Barcode images require a platform-specific target or a registered image backend.");
			set => current = value;
		}

		public abstract NativePlatformImage Render(BitMatrix matrix, Color foreground, Color background);

		public abstract Task WriteToStreamAsync(NativePlatformImage image, Stream stream, BarcodeImageOptions options, CancellationToken cancellationToken);

		public abstract Task<ImageLuminanceData> DecodeAsync(Stream imageStream, CancellationToken cancellationToken);
	}
}
