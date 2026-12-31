using System.Runtime.Versioning;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Platform;
using Microsoft.Maui.Platforms.Linux.Gtk4.Hosting;
using Microsoft.Maui.Platforms.Linux.Gtk4.Platform;
using ZXing.Net.Maui.Controls;
using MauiBarcodeFormat = ZXing.Net.Maui.BarcodeFormat;

namespace ZXing.Net.MAUI.Tests;

[SupportedOSPlatform("linux")]
[Collection("GTK")]
public class GtkViewHandlerTests
{
	[GtkFact]
	public void CameraPlaceholdersRespectVisibilityAndInputTransparency()
	{
		using var app = CreateApp();
		var context = new GtkMauiContext(app.Services);
		foreach (var view in new View[] { new CameraView(), new CameraBarcodeReaderView() })
		{
			var handler = view.ToHandler(context);
			try
			{
				var widget = Assert.IsAssignableFrom<Gtk.Widget>(handler.PlatformView);
				view.IsVisible = false;
				Assert.False(widget.GetVisible());

				view.IsVisible = true;
				Assert.True(widget.GetVisible());
				view.InputTransparent = true;
				Assert.False(widget.GetCanTarget());
				view.InputTransparent = false;
				Assert.True(widget.GetCanTarget());
			}
			finally
			{
				handler.DisconnectHandler();
			}
		}
	}

	[GtkFact]
	public void ChangingBarcodeMarginUpdatesTheRenderedImage()
	{
		using var app = CreateApp();
		var view = new BarcodeGeneratorView { Format = MauiBarcodeFormat.QrCode, Value = "HELLO-GTK", BarcodeMargin = 1 };
		var handler = view.ToHandler(new GtkMauiContext(app.Services));
		try
		{
			// Before layout, the QR code renders at one pixel per module.
			var picture = Assert.IsType<Gtk.Picture>(handler.PlatformView);
			int ImageWidth() => Assert.IsAssignableFrom<Gdk.Texture>(picture.GetPaintable()).GetWidth();

			var originalWidth = ImageWidth();
			view.BarcodeMargin = 4;
			Assert.Equal(originalWidth + 6, ImageWidth());
		}
		finally
		{
			handler.DisconnectHandler();
		}
	}

	static MauiApp CreateApp()
	{
		Gtk.Module.Initialize();
		Gtk.Functions.Init();
		return MauiApp.CreateBuilder().UseMauiAppLinuxGtk4<Application>().UseBarcodeReader().Build();
	}
}

sealed class GtkFactAttribute : FactAttribute
{
	public GtkFactAttribute()
	{
		if (!OperatingSystem.IsLinux() || Environment.GetEnvironmentVariable("RUN_GTK_RUNTIME_TESTS") != "1")
			Skip = "Requires Linux, GTK4, a display and RUN_GTK_RUNTIME_TESTS=1.";
	}
}
