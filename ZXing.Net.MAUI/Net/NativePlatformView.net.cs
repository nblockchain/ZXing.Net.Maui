using System;

namespace ZXing.Net.Maui
{
    public class NativePlatformCameraPreviewView
    {
    }

    public class NativePlatformImageView
    {
    }

    public class NativePlatformView
    {
    }

    /// <summary>Owns the image created by the registered backend. Dispose it after use.</summary>
    public class NativePlatformImage : IDisposable
    {
        public NativePlatformImage() { }

        internal NativePlatformImage(IDisposable value) => Value = value;

        internal IDisposable Value { get; }

        public void Dispose() => Value?.Dispose();
    }
}
