using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Represents an ellipse that can be filled and/or outlined.
    /// </summary>
    public struct DrawableEllipse : IGeometryPrimitive
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>Gets or sets the center of the ellipse.</summary>
        public Vector2 Center { get; set; }
        /// <summary>Gets or sets the horizontal radius of the ellipse.</summary>
        public float RadiusX { get; set; }
        /// <summary>Gets or sets the vertical radius of the ellipse.</summary>
        public float RadiusY { get; set; }
        /// <summary>Gets or sets the fill color of the ellipse.</summary>
        public Color4 FillColor { get; set; }
        /// <summary>Gets or sets the outline color of the ellipse.</summary>
        public Color4 OutlineColor { get; set; }
        /// <summary>Gets or sets the width of the outline stroke.</summary>
        public float StrokeWidth { get; set; }
        /// <summary>Gets or sets the drawing style of the ellipse.</summary>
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
                context.FillEllipse(Center, RadiusX, RadiusY, FillColor);

            if (Style.HasFlag(DrawStyle.Outline) && StrokeWidth > 0f)
            {
                context.DrawEllipse(
                    Center,
                    RadiusX,
                    RadiusY,
                    OutlineColor,
                    StrokeWidth);
            }
        }
    }
}
