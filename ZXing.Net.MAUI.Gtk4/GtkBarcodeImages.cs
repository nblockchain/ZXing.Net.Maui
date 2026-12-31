using System;
using System.Runtime.Versioning;
using GdkPixbuf;

[assembly: SupportedOSPlatform("linux")]

namespace ZXing.Net.Maui.Gtk4
{
	public static class GtkBarcodeImages
	{
		// GirCore installs a native library resolver. Serialize first use even in a headless process.
		static readonly Lazy<GtkBarcodeImageBackend> backend = new(() =>
		{
			GdkPixbuf.Module.Initialize();
			return new GtkBarcodeImageBackend();
		});

		/// <summary>Enable barcode image generation and decoding without creating a MAUI application.</summary>
		public static void Register()
		{
			if (!OperatingSystem.IsLinux())
				throw new PlatformNotSupportedException("The GTK4 barcode backend requires Linux.");

			BarcodeImageBackend.Current = backend.Value;
		}

		/// <summary>Create a new pixbuf from a generated GTK4 image. The caller must dispose it.</summary>
		public static Pixbuf ToPixbuf(this NativePlatformImage image)
		{
			ArgumentNullException.ThrowIfNull(image);
			if (image is not GtkBarcodeImage barcode)
				throw new ArgumentException("Not a GTK4 barcode image.", nameof(image));

			return barcode.CreatePixbuf();
		}
	}

	// Keep the generated image managed so the neutral API needs no disposal contract.
	internal sealed class GtkBarcodeImage(byte[] pixels, int width, int height, int rowStride) : NativePlatformImage
	{
		public Pixbuf CreatePixbuf()
		{
			using var bytes = GLib.Bytes.New(pixels);
			return Pixbuf.NewFromBytes(bytes, Colorspace.Rgb, true, 8, width, height, rowStride);
		}
	}
}
