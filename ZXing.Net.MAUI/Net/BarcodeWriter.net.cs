using GdkPixbuf;
using Microsoft.Maui.Graphics;

namespace ZXing.Net.Maui
{
    public class BarcodeWriter : BarcodeWriter<Pixbuf>, IBarcodeWriter
    {
        readonly BarcodePixbufRenderer pixbufRenderer;

        public BarcodeWriter()
            => Renderer = (pixbufRenderer = new BarcodePixbufRenderer());

        public Color ForegroundColor
        {
            get => pixbufRenderer.ForegroundColor;
            set => pixbufRenderer.ForegroundColor = value;
        }

        public Color BackgroundColor
        {
            get => pixbufRenderer.BackgroundColor;
            set => pixbufRenderer.BackgroundColor = value;
        }
    }
}
