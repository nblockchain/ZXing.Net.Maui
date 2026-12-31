using Microsoft.Maui.Graphics;
using ZXing.Common;
using ZXing.Rendering;

namespace ZXing.Net.Maui
{
    public class BarcodeWriter : BarcodeWriter<NativePlatformImage>
    {
        public BarcodeWriter() => Renderer = new ImageRenderer(this);

        public Color ForegroundColor { get; set; }

        public Color BackgroundColor { get; set; }

        sealed class ImageRenderer(BarcodeWriter writer) : IBarcodeRenderer<NativePlatformImage>
        {
            public NativePlatformImage Render(BitMatrix matrix, ZXing.BarcodeFormat format, string content)
                => BarcodeImageBackend.Current.Render(matrix, writer.ForegroundColor, writer.BackgroundColor);

            public NativePlatformImage Render(BitMatrix matrix, ZXing.BarcodeFormat format, string content, EncodingOptions options)
                => Render(matrix, format, content);
        }
    }
}
