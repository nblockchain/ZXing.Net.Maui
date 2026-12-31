using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ZXing.Net.Maui
{
	public static partial class BarcodeGenerator
	{
		private static partial Task WriteImageToStreamAsync(
			NativePlatformImage image,
			Stream stream,
			BarcodeImageOptions options,
			CancellationToken cancellationToken)
			=> BarcodeImageBackend.Current.WriteToStreamAsync(image, stream, options, cancellationToken);
	}
}
