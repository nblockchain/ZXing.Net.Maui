using System.Runtime.Versioning;
using Microsoft.Maui.Graphics;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Gtk4;
using MauiBarcodeFormat = ZXing.Net.Maui.BarcodeFormat;

namespace ZXing.Net.MAUI.Tests;

[SupportedOSPlatform("linux")]
[Collection("GTK")]
public class GtkBarcodeImageTests
{
	const string Value = "HELLO-GTK";

	[Fact]
	public async Task ConcurrentGenerationWorksWithoutAGtkApplication()
	{
		if (!OperatingSystem.IsLinux())
			return;

		using var start = new Barrier(2);
		void Generate()
		{
			Assert.True(start.SignalAndWait(TimeSpan.FromSeconds(10)));
			GtkBarcodeImages.Register();
			using var pixbuf = BarcodeGenerator.Generate(Value).ToPixbuf();
			Assert.Equal(BarcodeGeneratorOptions.Default.Width, pixbuf.Width);
		}

		await Task.WhenAll(Task.Run(Generate), Task.Run(Generate));
	}

	[Fact]
	public async Task GeneratedImageCanBeReusedAfterDisposingItsPixbuf()
	{
		if (!OperatingSystem.IsLinux())
			return;

		GtkBarcodeImages.Register();
		var image = await BarcodeGenerator.GenerateAsync(Value);
		Assert.IsNotAssignableFrom<IDisposable>(image);

		using (var first = image.ToPixbuf())
			Assert.Equal(BarcodeGeneratorOptions.Default.Width, first.Width);

		using var second = image.ToPixbuf();
		Assert.Equal(BarcodeGeneratorOptions.Default.Width, second.Width);
	}

	[Fact]
	public async Task ExportedFileCanBeDecoded()
	{
		if (!OperatingSystem.IsLinux())
			return;

		GtkBarcodeImages.Register();
		var path = Path.GetTempFileName();
		try
		{
			await BarcodeGenerator.WriteToFileAsync(Value, path);
			var results = await BarcodeReader.DecodeFromFileAsync(path);
			Assert.Equal(Value, Assert.Single(results!).Value);
		}
		finally
		{
			File.Delete(path);
		}
	}

	[Theory]
	[InlineData(MauiBarcodeFormat.QrCode, BarcodeImageFormat.Png, false)]
	[InlineData(MauiBarcodeFormat.QrCode, BarcodeImageFormat.Png, true)]
	[InlineData(MauiBarcodeFormat.QrCode, BarcodeImageFormat.Jpeg, false)]
	[InlineData(MauiBarcodeFormat.QrCode, BarcodeImageFormat.Jpeg, true)]
	[InlineData(MauiBarcodeFormat.Code128, BarcodeImageFormat.Png, false)]
	public async Task GeneratedImageCanBeDecoded(MauiBarcodeFormat format, BarcodeImageFormat imageFormat, bool transparent)
	{
		if (!OperatingSystem.IsLinux())
			return;

		GtkBarcodeImages.Register();
		using var stream = new MemoryStream();
		await BarcodeGenerator.WriteToStreamAsync(
			Value,
			stream,
			new BarcodeGeneratorOptions
			{
				Format = format,
				Width = 301,
				Height = 301,
				Margin = 4,
				ForegroundColor = Colors.DarkBlue,
				BackgroundColor = transparent ? Colors.Transparent : Colors.White
			},
			new BarcodeImageOptions { Format = imageFormat });

		stream.Position = 0;
		var results = await BarcodeReader.DecodeAsync(stream, new BarcodeReaderOptions { Formats = format });

		var result = Assert.Single(results!);
		Assert.Equal(Value, result.Value);
		Assert.Equal(format, result.Format);
	}
}
