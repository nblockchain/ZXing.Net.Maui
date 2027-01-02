using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Handlers;
#if GTK
using Microsoft.Maui.Platforms.Linux.Gtk4.Handlers;
#endif
using System.Linq;
using System;
using ZXing;

#nullable enable

namespace ZXing.Net.Maui
{
#if GTK
	public partial class BarcodeGeneratorViewHandler : GtkViewHandler<IBarcodeGeneratorView, NativePlatformImageView>
#else
	public partial class BarcodeGeneratorViewHandler : ViewHandler<IBarcodeGeneratorView, NativePlatformImageView>
#endif
	{
		Size desiredSize;
		readonly BarcodeWriter writer;

		public static PropertyMapper<IBarcodeGeneratorView, BarcodeGeneratorViewHandler> BarcodeGeneratorViewMapper = new(
#if GTK
			// Handles the properties shared by all views, such as IsVisible and Opacity
			ViewMapper
#endif
		)
		{
			[nameof(IBarcodeGeneratorView.Format)] = MapUpdateBarcode,
			[nameof(IBarcodeGeneratorView.Value)] = MapUpdateBarcode,
			[nameof(IBarcodeGeneratorView.ForegroundColor)] = MapUpdateBarcode,
			[nameof(IBarcodeGeneratorView.BackgroundColor)] = MapUpdateBarcode,
			[nameof(IBarcodeGeneratorView.BarcodeMargin)] = MapUpdateBarcode,
			[nameof(IBarcodeGeneratorView.CharacterSet)] = MapUpdateBarcode,
		};

		public BarcodeGeneratorViewHandler() : base(BarcodeGeneratorViewMapper)
		{
			writer = new BarcodeWriter();
		}

		public BarcodeGeneratorViewHandler(PropertyMapper? mapper = null) : base(mapper ?? BarcodeGeneratorViewMapper)
		{
			writer = new BarcodeWriter();
		}

		public override void PlatformArrange(Rect rect)
		{
			base.PlatformArrange(rect);

			// Don't update if it's the same size, otherwise we could infinite loop
			if (desiredSize.Width == rect.Width && desiredSize.Height == rect.Height)
				return;

			desiredSize = rect.Size;

			UpdateBarcode();
		}

		protected override NativePlatformImageView CreatePlatformView()
		{
#if IOS || MACCATALYST
			return new UIKit.UIImageView { BackgroundColor = UIKit.UIColor.Clear };
#elif ANDROID
			NativePlatformImageView imageView = new(Context);
			imageView.SetBackgroundColor(Android.Graphics.Color.Transparent);
			return imageView;
#elif WINDOWS
            return new NativePlatformImageView();
#elif GTK
			var picture = Gtk.Picture.New();
			picture.SetCanShrink(true);
			picture.SetContentFit(Gtk.ContentFit.Contain);
			return picture;
#else
			throw new NotImplementedException();
#endif
		}

		protected override void ConnectHandler(NativePlatformImageView nativeView)
		{
			base.ConnectHandler(nativeView);

			UpdateBarcode();
		}

		void UpdateBarcode()
		{
			writer.Format = VirtualView.Format.ToZXingList().FirstOrDefault();
			writer.Options.Width = (int)desiredSize.Width;
			writer.Options.Height = (int)desiredSize.Height;
			writer.Options.Margin = VirtualView.BarcodeMargin;
			writer.ForegroundColor = VirtualView.ForegroundColor;
			writer.BackgroundColor = VirtualView.BackgroundColor;

			if (string.IsNullOrEmpty(VirtualView.CharacterSet))
				writer.Options.Hints.Remove(EncodeHintType.CHARACTER_SET);
			else
				writer.Options.Hints[EncodeHintType.CHARACTER_SET] = VirtualView.CharacterSet;

			// Independent bindings can supply the value before the format.
			NativePlatformImage? image = null;
			if (writer.Format != default && !string.IsNullOrEmpty(VirtualView.Value))
				image = writer.Write(VirtualView.Value);

#if IOS || MACCATALYST
			PlatformView.Image = image;
#elif ANDROID
			PlatformView.SetImageBitmap(image);
#elif WINDOWS
            PlatformView.Source = image;
#elif GTK
			using var texture = image is null ? null : Gdk.Texture.NewForPixbuf(image);
			PlatformView.SetPaintable(texture);
			image?.Dispose();
#endif
		}

		public static void MapUpdateBarcode(BarcodeGeneratorViewHandler handler, IBarcodeGeneratorView barcodeGeneratorView)
		{
#if GTK
			// Let Gtk.Picture measure the barcode at its natural aspect ratio, not
			// the size previously allocated to an empty (or different) barcode.
			handler.desiredSize = Size.Zero;
#endif
			handler.UpdateBarcode();
#if GTK
			barcodeGeneratorView.InvalidateMeasure();
#endif
		}
	}
}
