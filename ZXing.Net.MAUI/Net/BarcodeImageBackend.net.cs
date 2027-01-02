using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;
using ZXing.Common;
using ZXing.Net.Maui.Readers;

#nullable enable

namespace ZXing.Net.Maui
{
	// Only the neutral target needs registration. The static image APIs also work without a MAUI host.
	internal abstract class BarcodeImageBackend
	{
		internal static volatile BarcodeImageBackend? Current;

		public abstract NativePlatformImage Render(BitMatrix matrix, Color? foreground, Color? background);

		public abstract Task WriteToStreamAsync(NativePlatformImage image, Stream stream, BarcodeImageOptions options, CancellationToken cancellationToken);

		public abstract Task<ImageLuminanceData> DecodeAsync(Stream imageStream, CancellationToken cancellationToken);
	}
}
