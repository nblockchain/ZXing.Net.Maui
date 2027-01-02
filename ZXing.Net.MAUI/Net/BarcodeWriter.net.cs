using Microsoft.Maui.Graphics;
using ZXing.Common;
using ZXing.Rendering;

namespace ZXing.Net.Maui
{
    public class BarcodeWriter : BarcodeWriter<NativePlatformImage>
    {
        public BarcodeWriter()
        {
            var backend = BarcodeImageBackend.Current;
            if (backend is not null)
                Renderer = new ImageRenderer(this, backend);
        }

        public Color ForegroundColor { get; set; }

        public Color BackgroundColor { get; set; }

        sealed class ImageRenderer(BarcodeWriter writer, BarcodeImageBackend backend) : IBarcodeRenderer<NativePlatformImage>
        {
            public NativePlatformImage Render(BitMatrix matrix, ZXing.BarcodeFormat format, string content)
                => backend.Render(matrix, writer.ForegroundColor, writer.BackgroundColor);

            public NativePlatformImage Render(BitMatrix matrix, ZXing.BarcodeFormat format, string content, EncodingOptions options)
                => Render(matrix, format, content);
        }
    }
}
