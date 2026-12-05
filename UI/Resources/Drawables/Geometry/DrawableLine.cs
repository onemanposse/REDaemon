using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Represents a line that can be rendered with a drawing context.
    /// </summary>
    /// <remarks>The line is not rendered when the stroke width is zero or negative.</remarks>
    public struct DrawableLine : IGeometryPrimitive
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>Gets or sets the starting point of the line.</summary>
        public Vector2 Start { get; set; }
        /// <summary>Gets or sets the ending position of the drawable line.</summary>
        public Vector2 End { get; set; }
        /// <summary>Gets or sets the color of the line.</summary>
        public Color4 Color { get; set; }
        /// <summary>Gets or sets the width of the line stroke.</summary>
        public float StrokeWidth { get; set; }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        ///<inheritdoc />
        public void Draw(IDrawingContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (StrokeWidth <= 0f)
                return;

            context.DrawLine(Start, End, Color, StrokeWidth);
        }
    }
}
