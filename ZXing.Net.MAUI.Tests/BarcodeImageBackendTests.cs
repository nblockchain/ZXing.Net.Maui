using ZXing.Net.Maui;
using MauiBarcodeFormat = ZXing.Net.Maui.BarcodeFormat;

namespace ZXing.Net.MAUI.Tests;

[Collection("GTK")]
public class BarcodeImageBackendTests : IDisposable
{
	// Serialize with the GTK tests and restore their process-wide registration after each test.
	readonly BarcodeImageBackend? previousBackend = BarcodeImageBackend.Current;

	public BarcodeImageBackendTests() => BarcodeImageBackend.Current = null;

	public void Dispose() => BarcodeImageBackend.Current = previousBackend;

	[Theory]
	[InlineData(MauiBarcodeFormat.QrCode)]
	[InlineData(MauiBarcodeFormat.Ean8)]
	public void GenerateWithoutBackendFailsBeforeEncoding(MauiBarcodeFormat format)
	{
		var options = new BarcodeGeneratorOptions { Format = format };

		// "HELLO" is valid for QR, but the EAN-8 encoder would throw ArgumentException.
		Assert.Throws<PlatformNotSupportedException>(() => BarcodeGenerator.Generate("HELLO", options));
	}

	[Fact]
	public async Task WriteWithoutBackendLeavesStreamUntouched()
	{
		using var stream = new MemoryStream();
		await Assert.ThrowsAsync<PlatformNotSupportedException>(() => BarcodeGenerator.WriteToStreamAsync("HELLO", stream));
		Assert.Equal(0, stream.Length);
	}

	[Fact]
	public async Task DecodeWithoutBackendFailsBeforeReadingStream()
	{
		using var stream = new MemoryStream([1, 2, 3]);
		Assert.Throws<PlatformNotSupportedException>(() => BarcodeReader.Decode(stream));
		await Assert.ThrowsAsync<PlatformNotSupportedException>(() => BarcodeReader.DecodeAsync(stream));
		Assert.Equal(0, stream.Position);
	}

	[Fact]
	public void WriterWithoutBackendKeepsNeutralDefaults()
	{
		var writer = new BarcodeWriter();
		Assert.Null(writer.Renderer);
		Assert.Null(writer.ForegroundColor);
		Assert.Null(writer.BackgroundColor);
	}
}
