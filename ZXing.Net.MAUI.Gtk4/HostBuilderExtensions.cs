using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;
using ZXing.Net.Maui.Controls;

namespace ZXing.Net.Maui.Gtk4
{
	public static class HostBuilderExtensions
	{
		public static MauiAppBuilder UseBarcodeReaderGtk4(this MauiAppBuilder builder)
			=> builder.UseBarcodeReaderGtk4<Readers.ZXingBarcodeReader>();

		public static MauiAppBuilder UseBarcodeReaderGtk4<TBarcodeReader>(this MauiAppBuilder builder)
			where TBarcodeReader : class, Readers.IBarcodeReader
		{
			GtkBarcodeImages.Register();
			builder.ConfigureMauiHandlers(handlers =>
			{
				handlers.AddHandler(typeof(CameraView), typeof(GtkCameraViewHandler));
				handlers.AddHandler(typeof(CameraBarcodeReaderView), typeof(GtkCameraViewHandler));
				handlers.AddHandler(typeof(BarcodeGeneratorView), typeof(GtkBarcodeGeneratorViewHandler));
			});
			builder.Services.AddTransient<Readers.IBarcodeReader, TBarcodeReader>();
			return builder;
		}
	}
}
