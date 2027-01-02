using Microsoft.Maui.Platforms.Linux.Gtk4.Handlers;

namespace ZXing.Net.Maui.Gtk4
{
	// Neither camera view can scan on GTK. Map ordinary view properties without requesting camera permissions.
	internal sealed class GtkCameraViewHandler : GtkViewHandler<ICameraView, Gtk.Box>
	{
		public GtkCameraViewHandler() : base(ViewMapper) { }

		protected override Gtk.Box CreatePlatformView() => Gtk.Box.New(Gtk.Orientation.Vertical, 0);
	}
}
