using System;
using System.Threading;

namespace ZXing.Net.Maui
{
	internal static class GtkPlatform
	{
		static readonly Lock initializationLock = new();

		/// <summary>
		/// Makes the GdkPixbuf bindings usable, even when no GTK application is running.
		/// </summary>
		/// <exception cref="PlatformNotSupportedException">The app is not running on Linux.</exception>
		public static void EnsureInitialized()
		{
			if (!OperatingSystem.IsLinux())
				throw new PlatformNotSupportedException("Barcode images require Android, iOS, MacCatalyst, Windows, or Linux with GTK.");

			// GirCore registers a native library resolver on first use, which must not race.
			lock (initializationLock)
				GdkPixbuf.Module.Initialize();
		}
	}
}
