using SharpGen.Runtime;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;

namespace REDaemon.UI.Rendering
{
    /// <summary>
    ///     Provides Direct2D rendering to a native window handle.
    /// </summary>
    public sealed class Direct2DRenderer : IDisposable
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private ID2D1Factory? _factory;
        private ID2D1HwndRenderTarget? _renderTarget;

        private IDWriteFactory? _writeFactory;

        private IRenderContext? _renderContext;

        private IntPtr _handle;
        private SizeI _size;

        private bool _disposed;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the Direct2D HWND render target.
        /// </summary>
        public ID2D1HwndRenderTarget? RenderTarget => _renderTarget;

        /// <summary>
        ///     Gets the Direct2D factory used to create rendering resources.
        /// </summary>
        public ID2D1Factory? Factory => _factory;

        /// <summary>
        ///     Gets the DirectWrite factory used by this renderer.
        /// </summary>
        public IDWriteFactory? DirectWriteFactory => _writeFactory;

        /// <summary>
        ///     Gets the render context used to draw content.
        /// </summary>
        public IRenderContext Context
        {
            get
            {
                return _renderContext ??= new Direct2DDrawingContext(this);
            }
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Attaches the renderer to a native window handle.
        /// </summary>
        /// <param name="handle">The native window handle.</param>
        /// <param name="size">The initial client-area size.</param>
        public void Attach(IntPtr handle, SizeI size)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (handle == IntPtr.Zero)
            {
                throw new ArgumentException(
                    "A valid window handle is required.",
                    nameof(handle));
            }

            Detach();

            _handle = handle;
            _size   = size;

            _factory      = D2D1.D2D1CreateFactory<ID2D1Factory>();
            _writeFactory = DWrite.DWriteCreateFactory<IDWriteFactory>();

            CreateRenderTarget();
        }


        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Begins a rendering frame.
        /// </summary>
        /// <returns>
        ///     True if the frame was successfully started; otherwise, false.
        /// </returns>
        public bool BeginFrame()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_handle == IntPtr.Zero)
                return false;

            if (_renderTarget is null)
            {
                CreateRenderTarget();

                if (_renderTarget is null)
                    return false;
            }

            _renderTarget.BeginDraw();

            return true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Ends the current rendering frame.
        /// </summary>
        public void EndFrame()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_renderTarget is null)
                return;

            Result result = _renderTarget.EndDraw();

            if (result == ResultCode.RecreateTarget)
            {
                _renderTarget.Dispose();
                _renderTarget = null;

                Program.WriteColor(
                    "Direct2D render target lost. It will be recreated.",
                    ConsoleColor.Yellow);

                return;
            }

            if (result.Failure)
            {
                throw new InvalidOperationException(
                    $"Direct2D rendering failed: {result}");
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Clears the current rendering target.
        /// </summary>
        /// <param name="color">The color used to clear the target.</param>
        public void Clear(Color4 color)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_renderTarget is null)
                return;

            _renderTarget.Clear(color);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Resizes the render target to match the client area.
        /// </summary>
        /// <param name="size">The new client-area size.</param>
        public void Resize(SizeI size)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            _size = size;

            if (_renderTarget is null ||
                size.Width <= 0 ||
                size.Height <= 0)
            {
                return;
            }

            _renderTarget.Resize(size);

            Program.WriteColor(
                $"Direct2D resized: {size.Width}x{size.Height}",
                ConsoleColor.Cyan);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Detaches the renderer from its current window handle.
        /// </summary>
        public void Detach()
        {
            _renderTarget?.Dispose();
            _renderTarget = null;

            _handle = IntPtr.Zero;
            _size = default;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Creates the HWND render target.
        /// </summary>
        private void CreateRenderTarget()
        {
            if (_factory is null || _handle == IntPtr.Zero)
            {
                return;
            }

            if (_size.Width <= 0 || _size.Height <= 0)
            {
                return;
            }

            HwndRenderTargetProperties properties = new()
            {
                Hwnd           = _handle,
                PixelSize      = _size,
                PresentOptions = PresentOptions.None
            };

            _renderTarget = _factory.CreateHwndRenderTarget(
                new RenderTargetProperties(),
                properties);

            Program.WriteColor(
                $"Direct2D initialized: {_size.Width}x{_size.Height}",
                ConsoleColor.Green);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Releases all Direct2D resources.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Detach();

            _writeFactory?.Dispose();
            _writeFactory = null;

            _factory?.Dispose();
            _factory = null;

            _renderContext = null;

            _disposed = true;
        }
    }
}
