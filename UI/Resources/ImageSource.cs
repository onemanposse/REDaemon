using Vortice.Direct2D1;
using Vortice.DXGI;
using Vortice.Mathematics;

using DCommon = Vortice.DCommon;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Represents an image resource with a retained source bitmap and a Direct2D bitmap.
    /// </summary>
    public sealed class ImageSource : IDisposable
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private byte[]? _pixels;
        private ID2D1Bitmap? _bitmap;
        private bool _disposed;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the image width in pixels.
        /// </summary>
        public int Width
        {
            get;
        }

        /// <summary>
        ///     Gets the image height in pixels.
        /// </summary>
        public int Height
        {
            get;
        }

        /// <summary>
        ///     Gets the pixel stride in bytes.
        /// </summary>
        public int Stride
        {
            get;
        }

        /// <summary>
        ///     Gets the rectangular bounds.
        /// </summary>
        public Rect Bounds => new Rect(Width, Height);

        /// <summary>
        ///     Gets the Direct2D bitmap, if one has been created.
        /// </summary>
        public ID2D1Bitmap? Bitmap => _bitmap;

        /// <summary>
        ///     Gets whether the image has been disposed.
        /// </summary>
        public bool IsDisposed => _disposed;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Loads an image from a file and copies its pixel data into memory.
        /// </summary>
        /// <param name="filename">The image file to load.</param>
        public ImageSource(string filename)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filename);

            using Bitmap source = new Bitmap(filename);

            Width = source.Width;
            Height = source.Height;
            Stride = checked(Width * 4);

            _pixels = new byte[checked(Stride * Height)];

            Rectangle rectangle = new Rectangle(0, 0, Width, Height);

            BitmapData data = source.LockBits(
                rectangle,
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppRgb);

            try
            {
                for (int y = 0; y < Height; y++)
                {
                    IntPtr sourceRow = IntPtr.Add(data.Scan0, y * data.Stride);
                    Marshal.Copy(sourceRow, _pixels, y * Stride, Stride);
                }
            }
            finally
            {
                source.UnlockBits(data);
            }
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Creates the Direct2D bitmap using the specified render target.
        /// </summary>
        /// <param name="renderTarget">The Direct2D render target.</param>
        public void CreateDeviceBitmap(ID2D1RenderTarget renderTarget)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            ArgumentNullException.ThrowIfNull(renderTarget);

            _bitmap?.Dispose();
            _bitmap = null;

            GCHandle handle = GCHandle.Alloc(_pixels!, GCHandleType.Pinned);

            try
            {
                BitmapProperties properties = new BitmapProperties(
                    new DCommon.PixelFormat(
                        Format.B8G8R8A8_UNorm,
                        DCommon.AlphaMode.Premultiplied),
                    96.0f,
                    96.0f);

                _bitmap = renderTarget.CreateBitmap(
                    new SizeI(Width, Height),
                    handle.AddrOfPinnedObject(),
                    (uint)Stride,
                    properties);
            }
            finally
            {
                handle.Free();
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Releases the Direct2D bitmap while retaining the source pixel data.
        /// </summary>
        public void ReleaseDeviceBitmap()
        {
            _bitmap?.Dispose();
            _bitmap = null;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Releases the Direct2D bitmap and retained source pixels.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            ReleaseDeviceBitmap();

            _pixels = null;
            _disposed = true;
        }
    }
}
