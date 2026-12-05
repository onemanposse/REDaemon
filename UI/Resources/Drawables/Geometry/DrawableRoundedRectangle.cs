using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Represents a rounded rectangle that can be rendered with an optional fill and outline.
    /// </summary>
    public struct DrawableRoundedRectangle : IGeometryPrimitive
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>Gets or sets the bounds of the rounded rectangle.</summary>
        public RectangleF Bounds { get; set; }
        /// <summary>Gets or sets the horizontal radius of the rounded corners.</summary>
        public float RadiusX { get; set; }
        /// <summary>Gets or sets the vertical radius of the rounded corners.</summary>
        public float RadiusY { get; set; }
        /// <summary>Gets or sets the fill color of the rounded rectangle.</summary>
        public Color4 FillColor { get; set; }
        /// <summary>Gets or sets the outline color of the rounded rectangle.</summary>
        public Color4 OutlineColor { get; set; }
        /// <summary>Gets or sets the width of the outline stroke.</summary>
        public float StrokeWidth { get; set; }
        /// <summary>Gets or sets the drawing style of the rounded rectangle.</summary>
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
            {
                context.FillRoundedRectangle(
                    Bounds,
                    RadiusX,
                    RadiusY,
                    FillColor);
            }

            if (Style.HasFlag(DrawStyle.Outline) && StrokeWidth > 0f)
            {
                context.DrawRoundedRectangle(
                    Bounds,
                    RadiusX,
                    RadiusY,
                    OutlineColor,
                    StrokeWidth);
            }
        }
    }
}
