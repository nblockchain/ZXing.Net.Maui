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

		/// <summary>Get the pixbuf owned by the generated image. Keep the image alive while using it.</summary>
		public static Pixbuf AsPixbuf(this NativePlatformImage image)
		{
			ArgumentNullException.ThrowIfNull(image);
			return image.Value as Pixbuf ?? throw new ArgumentException("Not a GTK4 barcode image.", nameof(image));
		}
	}
}
