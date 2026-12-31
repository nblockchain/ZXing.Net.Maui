using System.IO;
using System.Threading;
using System.Threading.Tasks;
using GdkPixbuf;

namespace ZXing.Net.Maui.Readers
{
	internal static partial class StillImageDecoder
	{
		public static partial async Task<ImageLuminanceData> DecodeAsync(Stream imageStream, CancellationToken cancellationToken)
		{
			GtkPlatform.EnsureInitialized();

			var encodedImage = await ImageStreamBuffer.ReadAllBytesAsync(imageStream, cancellationToken).ConfigureAwait(false);
			cancellationToken.ThrowIfCancellationRequested();

			using var image = LoadImage(encodedImage);

			var width = image.Width;
			var height = image.Height;
			var luminance = new byte[checked(width * height)];

			using var pixels = image.ReadPixelBytes();
			LuminanceBuffer.Rgba32ToLuminance(pixels.GetRegionSpan<byte>(0, pixels.GetSize()), width, height, image.Rowstride, luminance);

			return new ImageLuminanceData(luminance, width, height);
		}

		// Returns the image as RGBA with any EXIF orientation already applied
		static Pixbuf LoadImage(byte[] encodedImage)
		{
			try
			{
				using var loader = PixbufLoader.New();
				loader.Write(encodedImage);
				loader.Close();

				using var image = loader.GetPixbuf();
				using var orientedImage = image?.ApplyEmbeddedOrientation();

				return orientedImage?.AddAlpha(false, 0, 0, 0)
					?? throw new InvalidDataException("The image stream did not contain bitmap-backed image data.");
			}
			catch (GLib.GException ex)
			{
				throw new InvalidDataException("The image stream could not be decoded as a Pixbuf.", ex);
			}
		}
	}
}
