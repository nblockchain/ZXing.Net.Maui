using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Handlers;
using System.Linq;
using System;
using ZXing;

#nullable enable

namespace ZXing.Net.Maui
{
	public partial class BarcodeGeneratorViewHandler : ViewHandler<IBarcodeGeneratorView, NativePlatformImageView>
	{
		Size desiredSize;
		readonly BarcodeWriter writer;

		public static PropertyMapper<IBarcodeGeneratorView, BarcodeGeneratorViewHandler> BarcodeGeneratorViewMapper =
			CreateMapper<BarcodeGeneratorViewHandler>(MapUpdateBarcode);

		internal static PropertyMapper<IBarcodeGeneratorView, THandler> CreateMapper<THandler>(
			Action<THandler, IBarcodeGeneratorView> update, params IPropertyMapper[] chained)
			where THandler : IElementHandler => new(chained)
		{
			[nameof(IBarcodeGeneratorView.Format)] = update,
			[nameof(IBarcodeGeneratorView.Value)] = update,
			[nameof(IBarcodeGeneratorView.ForegroundColor)] = update,
			[nameof(IBarcodeGeneratorView.BackgroundColor)] = update,
			[nameof(IBarcodeGeneratorView.BarcodeMargin)] = update,
			[nameof(IBarcodeGeneratorView.CharacterSet)] = update,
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
#else
			throw new NotImplementedException();
#endif
		}

		protected override void ConnectHandler(NativePlatformImageView nativeView)
		{
			base.ConnectHandler(nativeView);

			UpdateBarcode();
		}

		internal static NativePlatformImage? RenderBarcode(BarcodeWriter writer, IBarcodeGeneratorView view, Size desiredSize)
		{
			writer.Format = view.Format.ToZXingList().FirstOrDefault();
			writer.Options.Width = (int)desiredSize.Width;
			writer.Options.Height = (int)desiredSize.Height;
			writer.Options.Margin = view.BarcodeMargin;
			writer.ForegroundColor = view.ForegroundColor;
			writer.BackgroundColor = view.BackgroundColor;

			if (string.IsNullOrEmpty(view.CharacterSet))
				writer.Options.Hints.Remove(EncodeHintType.CHARACTER_SET);
			else
				writer.Options.Hints[EncodeHintType.CHARACTER_SET] = view.CharacterSet;

			// Independent bindings can supply the value before the format.
			return writer.Format == default || string.IsNullOrEmpty(view.Value) ? null : writer.Write(view.Value);
		}

		void UpdateBarcode()
		{
			var image = RenderBarcode(writer, VirtualView, desiredSize);

#if IOS || MACCATALYST
			PlatformView.Image = image;
#elif ANDROID
			PlatformView.SetImageBitmap(image);
#elif WINDOWS
            PlatformView.Source = image;
#endif
		}

		public static void MapUpdateBarcode(BarcodeGeneratorViewHandler handler, IBarcodeGeneratorView barcodeGeneratorView)
			=> handler.UpdateBarcode();
	}
}
