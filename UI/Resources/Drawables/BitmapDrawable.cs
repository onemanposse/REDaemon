using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Draws a bitmap image within the specified bounds.
    /// </summary>
    public class BitmapDrawable : IDrawableSource
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly ImageSource _imageSource;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the <see cref="BitmapDrawable"/> class.
        /// </summary>
        /// <param name="imageSource">The image source used by the drawable.</param>
        public BitmapDrawable(ImageSource imageSource)
        {
            ArgumentNullException.ThrowIfNull(imageSource);

            _imageSource = imageSource;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        ///<inheritdoc />
        public void Draw(IDrawingContext context, Rect bounds)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (_imageSource.IsDisposed || _imageSource.Bitmap is null)
                return;

            context.DrawImage(_imageSource, bounds);
        }
    }
}
