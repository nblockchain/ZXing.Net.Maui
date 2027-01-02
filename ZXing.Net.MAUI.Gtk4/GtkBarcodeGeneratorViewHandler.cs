using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Platforms.Linux.Gtk4.Handlers;

namespace ZXing.Net.Maui.Gtk4
{
	internal sealed class GtkBarcodeGeneratorViewHandler : GtkViewHandler<IBarcodeGeneratorView, Gtk.Picture>
	{
		static readonly PropertyMapper<IBarcodeGeneratorView, GtkBarcodeGeneratorViewHandler> mapper =
			BarcodeGeneratorViewHandler.CreateMapper<GtkBarcodeGeneratorViewHandler>(MapUpdateBarcode, ViewMapper);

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

		static void MapUpdateBarcode(GtkBarcodeGeneratorViewHandler handler, IBarcodeGeneratorView view)
		{
			// Let Gtk.Picture measure the barcode at its natural aspect ratio, not
			// the size previously allocated to an empty (or different) barcode.
			handler.desiredSize = Size.Zero;
			handler.UpdateBarcode();
			view.InvalidateMeasure();
		}

		void UpdateBarcode()
		{
			using var pixbuf = BarcodeGeneratorViewHandler.RenderBarcode(writer, VirtualView, desiredSize)?.ToPixbuf();
			using var texture = pixbuf is null ? null : Gdk.Texture.NewForPixbuf(pixbuf);
			PlatformView.SetPaintable(texture);
		}
	}
}
