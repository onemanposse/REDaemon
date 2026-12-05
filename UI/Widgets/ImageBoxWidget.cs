
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;

using Vortice.Mathematics;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Displays an image within the widget bounds.
    /// </summary>
    public sealed class ImageBoxWidget : StyledWidget
    {
        /// <summary>
        ///     Gets or sets the image displayed by the widget.
        /// </summary>
        public ImageSource? Image { get; set; }

        /// <summary>
        ///     Gets or sets whether the image preserves its aspect ratio.
        /// </summary>
        public bool PreserveAspect { get; set; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImageBoxWidget"/> class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used to render the widget.</param>
        /// <param name="image">The image to display.</param>
        /// <param name="preserveAspect">Whether to preserve the image aspect ratio.</param>
        public ImageBoxWidget(
            IDrawingContext drawingContext,
            ImageSource? image = null,
            bool preserveAspect = false)
            : base(drawingContext)
        {
            Image = image;
            PreserveAspect = preserveAspect;
        }

        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible)
                return;

            DrawBackground();

            if (DrawingContext is not null &&
                Image is not null &&
                !Image.IsDisposed &&
                Image.Bitmap is not null)
            {
                Rect destination = Bounds;

                if (PreserveAspect)
                {
                    float scaleX = Bounds.Width / Image.Bitmap.Size.Width;
                    float scaleY = Bounds.Height / Image.Bitmap.Size.Height;
                    float scale = scaleX < scaleY ? scaleX : scaleY;

                    float width = Image.Bitmap.Size.Width * scale;
                    float height = Image.Bitmap.Size.Height * scale;

                    destination = new Rect(
                        Bounds.X + (Bounds.Width - width) / 2.0f,
                        Bounds.Y + (Bounds.Height - height) / 2.0f,
                        width,
                        height);
                }

                DrawingContext.DrawImage(Image, destination);
            }

            DrawBorder();

            base.Draw();
        }
    }
}
