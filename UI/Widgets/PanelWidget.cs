
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;

using Vortice.Mathematics;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Represents a container for other widgets.
    /// </summary>
    public class PanelWidget : Widget
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the background color.
        /// </summary>
        public Color4 BackgroundColor { get; set; } = PrefabColors.Transparent;

        /// <summary>
        ///     Gets or sets the border color.
        /// </summary>
        public Color4 BorderColor { get; set; } = PrefabColors.Transparent;

        /// <summary>
        ///     Gets or sets the border thickness.
        /// </summary>
        public float BorderThickness { get; set; } = 1.0f;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the PanelWidget class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used by the panel.</param>
        public PanelWidget(IDrawingContext drawingContext)
            : base(drawingContext)
        {
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible)
                return;

            if (BackgroundColor.A > 0.0f)
                DrawingContext?.FillRectangle(this.Bounds, BackgroundColor);

            if (BorderThickness > 0.0f && BorderColor.A > 0.0f)
                DrawingContext?.DrawRectangle(this.Bounds, BorderColor, BorderThickness);

            DrawingContext?.PushClip(this.Bounds);

            try
            {
                base.Draw();
            }
            finally
            {
                DrawingContext?.PopClip();
            }
        }
    }
}
