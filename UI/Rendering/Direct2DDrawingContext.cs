using REDaemon.UI.Resources;
using Font = REDaemon.UI.Resources.Font;

using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;

namespace REDaemon.UI.Rendering
{
    /// <summary>
    ///     Provides Direct2D and DirectWrite drawing operations for the UI system.
    /// </summary>
    public sealed class Direct2DDrawingContext : IRenderContext, IDisposable
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly Direct2DRenderer _renderer;

        private readonly HashSet<ImageSource> _images = new();

        private ID2D1HwndRenderTarget? _lastRenderTarget;

        private bool _isDrawing;
        private int _clipDepth;
        private bool _disposed;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets whether the rendering context is currently rendering a frame.
        /// </summary>
        public bool IsDrawing => _isDrawing;

        /// <inheritdoc />
        public SizeI Size => _renderer.RenderTarget?.PixelSize ?? default;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new Direct2D drawing context.
        /// </summary>
        /// <param name="renderer">The Direct2D renderer providing the rendering resources.</param>
        public Direct2DDrawingContext(Direct2DRenderer renderer)
        {
            ArgumentNullException.ThrowIfNull(renderer);

            _renderer = renderer;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================
        //  Renderer
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Attaches the drawing context to a native window and initializes its rendering surface.
        /// </summary>
        /// <param name="handle">The native window handle.</param>
        /// <param name="size">The initial dimensions of the rendering surface.</param>
        public void Attach(IntPtr handle, SizeI size)
        {
            _renderer.Attach(handle, size);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Detaches the drawing context from its associated native window and releases
        ///     the rendering surface resources.
        /// </summary>
        public void Detach()
        {
            _renderer.Detach();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Resizes the rendering surface to match the specified dimensions.
        /// </summary>
        /// <param name="size">The new dimensions of the rendering surface.</param>
        public void Resize(SizeI size)
        {
            _renderer.Resize(size);
        }

        //  Frame Management
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Begins a new rendering frame.
        /// </summary>
        /// <returns>
        ///     True if the frame was successfully started; otherwise, false.
        /// </returns>
        public bool BeginFrame()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_isDrawing)
            {
                throw new InvalidOperationException(
                    "A rendering frame is already in progress.");
            }

            if (!_renderer.BeginFrame())
                return false;

            ID2D1HwndRenderTarget? renderTarget = _renderer.RenderTarget;

            if (renderTarget is null)
            {
                _renderer.EndFrame();
                return false;
            }

            if (!ReferenceEquals(renderTarget, _lastRenderTarget))
            {
                foreach (ImageSource image in _images)
                {
                    image.ReleaseDeviceBitmap();
                }

                _lastRenderTarget = renderTarget;
            }

            _isDrawing = true;

            return true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Completes the current rendering frame.
        /// </summary>
        public void EndFrame()
        {
            EnsureDrawing();

            bool unbalancedClipping = _clipDepth > 0;

            try
            {
                ID2D1HwndRenderTarget target = GetRenderTarget();

                while (_clipDepth > 0)
                {
                    target.PopAxisAlignedClip();
                    _clipDepth--;
                }

                _renderer.EndFrame();
            }
            finally
            {
                _isDrawing = false;
            }

            if (unbalancedClipping)
            {
                throw new InvalidOperationException(
                    "The rendering frame ended with unbalanced clipping regions.");
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Clears the current rendering surface.
        /// </summary>
        /// <param name="color">The color used to clear the surface.</param>
        public void Clear(Color4 color)
        {
            EnsureDrawing();

            _renderer.Clear(color);
        }

        //--------------------------------------------------------------------------------------------------
        //  Clipping
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Pushes an axis-aligned clipping rectangle onto the rendering context.
        /// </summary>
        /// <param name="bounds">The bounds of the clipping rectangle.</param>
        public void PushClip(Rect bounds)
        {
            ID2D1HwndRenderTarget target = GetRenderTarget();

            target.PushAxisAlignedClip(bounds, AntialiasMode.Aliased);

            _clipDepth++;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes the most recently pushed clipping rectangle.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        ///     No clipping rectangle is currently pushed.
        /// </exception>
        public void PopClip()
        {
            EnsureDrawing();

            if (_clipDepth <= 0)
                throw new InvalidOperationException("There are no clipping regions to pop.");

            ID2D1HwndRenderTarget target = GetRenderTarget();

            target.PopAxisAlignedClip();

            _clipDepth--;
        }

        //--------------------------------------------------------------------------------------------------
        //  Line Drawing
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public void DrawLine(Vector2 start, Vector2 end, Color4 color, float strokeWidth = 1.0f)
        {
            // Ignore if the color is transparent or the stroke is invisible.
            if (color.A <= 0f || strokeWidth <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.DrawLine(start, end, brush, strokeWidth);
        }

        //--------------------------------------------------------------------------------------------------
        //  Rectangle Drawing
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public void FillRectangle(Rect bounds, Color4 color)
        {
            // Ignore if the rectangle is empty or the color is transparent.

            if (bounds == Rect.Empty || color.A <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.FillRectangle(bounds, brush);
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void DrawRectangle(Rect bounds, Color4 color, float strokeWidth)
        {
            // Ignore if the rectangle is empty, the color is transparent, or the stroke is invisible.

            if (bounds == Rect.Empty || color.A <= 0f || strokeWidth <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.DrawRectangle(bounds, brush, strokeWidth);
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void FillRoundedRectangle(
            RectangleF bounds,
            float radiusX,
            float radiusY,
            Color4 color)
        {
            // Ignore if the rectangle is empty or the color is transparent.

            if (bounds == RectangleF.Empty || color.A <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            RoundedRectangle rectangle = new(bounds, radiusX, radiusY);

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.FillRoundedRectangle(rectangle, brush);
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void DrawRoundedRectangle(
            RectangleF bounds,
            float radiusX,
            float radiusY,
            Color4 color,
            float strokeWidth)
        {
            // Ignore if the rectangle is empty, the color is transparent, or the stroke is invisible.

            if (bounds == RectangleF.Empty || color.A <= 0f || strokeWidth <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            RoundedRectangle rectangle = new(bounds, radiusX, radiusY);

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.DrawRoundedRectangle(rectangle, brush, strokeWidth);
        }

        //--------------------------------------------------------------------------------------------------
        //  Ellipse Drawing
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public void FillEllipse(Vector2 center, float radiusX, float radiusY, Color4 color)
        {
            // Ignore if either radius is zero or the color is transparent.

            if ( radiusX <= 0f || radiusY <= 0f || color.A <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            Ellipse ellipse = new(center, radiusX, radiusY);

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.FillEllipse(ellipse, brush);
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void DrawEllipse(
            Vector2 center,
            float radiusX,
            float radiusY,
            Color4 color,
            float strokeWidth)
        {
            // Ignore if the color is transparent, or the stroke is invisible.

            if (color.A <= 0f || strokeWidth <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            Ellipse ellipse = new(center, radiusX, radiusY);

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            target.DrawEllipse(ellipse, brush, strokeWidth);
        }

        //--------------------------------------------------------------------------------------------------
        //  Text Drawing
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public void DrawText(
            string text,
            Rect bounds,
            Font font,
            Color4 color,
            HorizontalTextAlignment horizontalAlignment,
            VerticalTextAlignment verticalAlignment)
        {
            ArgumentNullException.ThrowIfNull(text);
            ArgumentNullException.ThrowIfNull(font);

            // Ignore if the text is blank or the color is completely transparent.
            if (String.IsNullOrWhiteSpace(text) || color.A <= 0f)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            using ID2D1SolidColorBrush brush = target.CreateSolidColorBrush(color);

            using IDWriteTextLayout layout = font.CreateTextLayout(
                text,
                bounds.Width,
                bounds.Height,
                horizontalAlignment,
                verticalAlignment);

            target.DrawTextLayout(
                new Vector2(bounds.X, bounds.Y),
                layout,
                brush);
        }

        //--------------------------------------------------------------------------------------------------
        //  Image Drawing
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException"><c>image</c> is null.</exception>
        /// <exception cref="ObjectDisposedException">The current context or object is disposed.</exception>
        public void DrawImage(ImageSource image, Rect bounds)
        {
            ArgumentNullException.ThrowIfNull(image);
            ObjectDisposedException.ThrowIf(image.IsDisposed, image);
            ObjectDisposedException.ThrowIf(_disposed, this);

            // Ignore if the source or destination rectangle is empty.

            if (image.Bounds == Rect.Empty || bounds == Rect.Empty)
                return;

            ID2D1HwndRenderTarget target = GetRenderTarget();

            _images.Add(image);

            if (image.Bitmap is null)
            {
                image.CreateDeviceBitmap(target);
            }

            target.DrawBitmap(
                image.Bitmap!,
                bounds,
                1.0f,
                BitmapInterpolationMode.Linear,
                image.Bounds);
        }

        //--------------------------------------------------------------------------------------------------
        //  Internal Helpers
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Gets the active render target.
        /// </summary>
        /// <returns>The active Direct2D render target.</returns>
        private ID2D1HwndRenderTarget GetRenderTarget()
        {
            EnsureDrawing();

            return _renderer.RenderTarget
                ?? throw new InvalidOperationException(
                    "The Direct2D render target is unavailable.");
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Ensures that a rendering frame is currently in progress.
        /// </summary>
        private void EnsureDrawing()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (!_isDrawing)
            {
                throw new InvalidOperationException(
                    "Drawing operations require an active rendering frame.");
            }
        }

        //--------------------------------------------------------------------------------------------------
        //  Disposal
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public void Dispose()
        {
            if (_disposed)
                return;

            foreach (var image in _images)  // Questionable.
                image.Dispose();

            _images.Clear();

            _lastRenderTarget = null;
            _isDrawing = false;

            _disposed = true;
        }
    }
}
