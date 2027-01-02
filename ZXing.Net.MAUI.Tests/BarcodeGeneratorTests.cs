using ZXing.Net.Maui;
using MauiBarcodeFormat = ZXing.Net.Maui.BarcodeFormat;

namespace ZXing.Net.MAUI.Tests;

[Collection("GTK")]
public class BarcodeGeneratorTests
{
	[Theory]
	[InlineData(MauiBarcodeFormat.QrCode)]
	[InlineData(MauiBarcodeFormat.Ean8)]
	public void GenerateWithoutBackendFailsBeforeEncoding(MauiBarcodeFormat format)
	{
		// The GTK tests in this collection register a process-wide backend on each run.
		BarcodeImageBackend.Current = null;
		var options = new BarcodeGeneratorOptions { Format = format };

		// "HELLO" is valid for QR, but the EAN-8 encoder would throw ArgumentException.
		Assert.Throws<PlatformNotSupportedException>(() => BarcodeGenerator.Generate("HELLO", options));
	}
}
