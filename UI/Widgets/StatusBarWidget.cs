
using Vortice.Mathematics;

using REDaemon.UI.Rendering;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Displays application status information.
    /// </summary>
    public sealed class StatusBarWidget : Widget
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the status message.
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the displayed zoom percentage.
        /// </summary>
        public int ZoomLevel { get; set; } = 100;

        /// <summary>
        ///     Gets or sets the font used to display status information.
        /// </summary>
        public Font? TextFont { get; set; }

        /// <summary>
        ///     Gets or sets the background color.
        /// </summary>
        public Color4 BackgroundColor { get; set; }

        /// <summary>
        ///     Gets or sets the text color.
        /// </summary>
        public Color4 ForegroundColor { get; set; }

        /// <summary>
        ///     Gets or sets the secondary text color.
        /// </summary>
        public Color4 SecondaryColor { get; set; }


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the StatusBarWidget class.
        /// </summary>
        /// <param name="context">The drawing context.</param>
        public StatusBarWidget(IDrawingContext context)
            : base(context)
        {
            ArgumentNullException.ThrowIfNull(context);

            Visible = true;
            Enabled = true;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible || DrawingContext is null)
                return;

            DrawingContext.FillRectangle(
                new Rect(X, Y, Width, Height),
                BackgroundColor);

            if (TextFont is not null)
            {
                float padding = 8.0f;

                DrawingContext.DrawText(
                    Status,
                    new Rect(
                        X + padding,
                        Y,
                        Width - padding * 2.0f,
                        Height),
                    TextFont,
                    ForegroundColor,
                    HorizontalTextAlignment.Leading,
                    VerticalTextAlignment.Center);

                string zoomText = $"Zoom: {ZoomLevel}%";

                DrawingContext.DrawText(
                    zoomText,
                    new Rect(
                        X + Width - 120.0f,
                        Y,
                        112.0f,
                        Height),
                    TextFont,
                    SecondaryColor,
                    HorizontalTextAlignment.Trailing,
                    VerticalTextAlignment.Center);
            }

            base.Draw();
        }
    }
}
