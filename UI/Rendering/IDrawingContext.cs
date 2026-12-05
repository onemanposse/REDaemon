using Vortice.Mathematics;

using REDaemon.UI.Resources;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon.UI.Rendering
{
    /// <summary>
    ///     Defines the drawing operations available to UI widgets.
    /// </summary>
    public interface IDrawingContext
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the dimensions of the drawing surface.
        /// </summary>
        SizeI Size
        {
            get;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Pushes a clipping rectangle onto the drawing context.
        /// </summary>
        /// <param name="bounds">The rectangular region to clip drawing operations to.</param>
        void PushClip(Rect bounds);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Restores the previous clipping region.
        /// </summary>
        void PopClip();

        //--------------------------------------------------------------------------------------------------
        //  Drawing Methods
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Draws a line between two points.
        /// </summary>
        /// <param name="start">The starting point of the line.</param>
        /// <param name="end">The ending point of the line.</param>
        /// <param name="color">The line color.</param>
        /// <param name="strokeWidth">The line thickness.</param>
        void DrawLine(Vector2 start, Vector2 end, Color4 color, float strokeWidth = 1.0f);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Fills a rectangle with a solid color.
        /// </summary>
        /// <param name="bounds">The rectangle's position and dimensions.</param>
        /// <param name="color">The fill color.</param>
        void FillRectangle(Rect bounds, Color4 color);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the outline of a rectangle.
        /// </summary>
        /// <param name="bounds">The rectangle's position and dimensions.</param>
        /// <param name="color">The outline color.</param>
        /// <param name="strokeWidth">The outline thickness.</param>
        void DrawRectangle(Rect bounds, Color4 color, float strokeWidth);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Fills a rounded rectangle with a solid color.
        /// </summary>
        /// <param name="bounds">The rectangle's position and dimensions.</param>
        /// <param name="radiusX">The horizontal corner radius.</param>
        /// <param name="radiusY">The vertical corner radius.</param>
        /// <param name="color">The fill color.</param>
        void FillRoundedRectangle(
            RectangleF bounds,
            float radiusX,
            float radiusY,
            Color4 color);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the outline of a rounded rectangle.
        /// </summary>
        /// <param name="bounds">The rectangle's position and dimensions.</param>
        /// <param name="radiusX">The horizontal corner radius.</param>
        /// <param name="radiusY">The vertical corner radius.</param>
        /// <param name="color">The outline color.</param>
        /// <param name="strokeWidth">The outline thickness.</param>
        void DrawRoundedRectangle(
            RectangleF bounds,
            float radiusX,
            float radiusY,
            Color4 color,
            float strokeWidth);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Fills an ellipse with a solid color.
        /// </summary>
        /// <param name="center">The ellipse's center point.</param>
        /// <param name="radiusX">The horizontal radius.</param>
        /// <param name="radiusY">The vertical radius.</param>
        /// <param name="color">The fill color.</param>
        void FillEllipse(Vector2 center, float radiusX, float radiusY, Color4 color);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the outline of an ellipse.
        /// </summary>
        /// <param name="center">The ellipse's center point.</param>
        /// <param name="radiusX">The horizontal radius.</param>
        /// <param name="radiusY">The vertical radius.</param>
        /// <param name="color">The outline color.</param>
        /// <param name="strokeWidth">The outline thickness.</param>
        void DrawEllipse(
            Vector2 center,
            float radiusX,
            float radiusY,
            Color4 color,
            float strokeWidth);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws text within the specified bounds.
        /// </summary>
        /// <param name="text">The text to draw.</param>
        /// <param name="bounds">The text layout bounds.</param>
        /// <param name="font">The font used to format the text.</param>
        /// <param name="color">The text color.</param>
        /// <param name="textAlignment">The horizontal text alignment.</param>
        /// <param name="paragraphAlignment">The vertical paragraph alignment.</param>
        void DrawText(
            string text,
            Rect bounds,
            Font font,
            Color4 color,
            HorizontalTextAlignment textAlignment,
            VerticalTextAlignment paragraphAlignment);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws an image within the specified bounds.
        /// </summary>
        /// <param name="image">The image resource to draw.</param>
        /// <param name="bounds">The destination rectangle.</param>
        void DrawImage(ImageSource image, Rect bounds);
    }
}
