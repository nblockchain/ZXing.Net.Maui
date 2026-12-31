using System;

namespace ZXing.Net.Maui
{
	internal static class GtkPlatform
	{
		/// <summary>
		/// Makes the GdkPixbuf bindings usable, even when no GTK application is running.
		/// </summary>
		/// <exception cref="PlatformNotSupportedException">The app is not running on Linux.</exception>
		public static void EnsureInitialized()
		{
			if (!OperatingSystem.IsLinux())
				throw new PlatformNotSupportedException("Barcode images require Android, iOS, MacCatalyst, Windows, or Linux with GTK.");

			GdkPixbuf.Module.Initialize();
		}
	}
}
