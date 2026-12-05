using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Represents a rectangular geometry primitive that can be filled and outlined.
    /// </summary>
    public struct DrawableRectangle : IGeometryPrimitive
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================
        
        /// <summary>Gets or sets the bounds of the rectangle.</summary>
        public Rect Bounds { get; set; }
        /// <summary>Gets or sets the fill color of the rectangle.</summary>
        public Color4 FillColor { get; set; }
        /// <summary>Gets or sets the outline color of the rectangle.</summary>
        public Color4 OutlineColor { get; set; }
        /// <summary>Gets or sets the width of the outline stroke.</summary>
        public float StrokeWidth { get; set; }
        /// <summary>Gets or sets the drawing style of the rectangle.</summary>
        public DrawStyle Style { get; set; }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        ///<inheritdoc />
        public void Draw(IDrawingContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (Style == DrawStyle.None)
                return;

            if (Style.HasFlag(DrawStyle.Fill))
                context.FillRectangle(Bounds, FillColor);

            if (Style.HasFlag(DrawStyle.Outline) && StrokeWidth > 0f)
                context.DrawRectangle(Bounds, OutlineColor, StrokeWidth);
        }
    }
}
