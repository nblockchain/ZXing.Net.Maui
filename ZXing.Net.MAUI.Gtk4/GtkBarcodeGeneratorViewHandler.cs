using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Platforms.Linux.Gtk4.Handlers;

namespace ZXing.Net.Maui.Gtk4
{
	internal sealed class GtkBarcodeGeneratorViewHandler : GtkViewHandler<IBarcodeGeneratorView, Gtk.Picture>
	{
		static readonly PropertyMapper<IBarcodeGeneratorView, GtkBarcodeGeneratorViewHandler> mapper =
			BarcodeGeneratorViewHandler.CreateMapper<GtkBarcodeGeneratorViewHandler>((handler, _) => handler.UpdateBarcode(), ViewMapper);

		readonly BarcodeWriter writer = new();
		Size desiredSize;

		public GtkBarcodeGeneratorViewHandler() : base(mapper) { }

		protected override Gtk.Picture CreatePlatformView()
		{
			var picture = Gtk.Picture.New();
			picture.SetCanShrink(true);
			picture.SetContentFit(Gtk.ContentFit.Contain);
			return picture;
		}

		public override void PlatformArrange(Rect rect)
		{
			base.PlatformArrange(rect);
			if (desiredSize == rect.Size)
				return;

			desiredSize = rect.Size;
			UpdateBarcode();
		}

		void UpdateBarcode()
		{
			using var image = BarcodeGeneratorViewHandler.RenderBarcode(writer, VirtualView, desiredSize);
			using var texture = image is null ? null : Gdk.Texture.NewForPixbuf(image.AsPixbuf());
			PlatformView.SetPaintable(texture);
		}
	}
}
