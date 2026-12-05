using Vortice.Mathematics;

using REDaemon.UI.Rendering;
using REDaemon.UI.Input;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Represents a text label.
    /// </summary>
    public class LabelWidget : StyledWidget, IMouseInput
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private bool _autoSize;

        private Color4? _foregroundColor;
        private Color4? _backgroundColor;
        private Color4? _borderColor;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets whether the widget automatically sizes itself to fit its text.
        /// </summary>
        public bool AutoSize
        {
            get => _autoSize;
            set
            {
                _autoSize = value;

                UpdateAutoSize();
            }
        }


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the LabelWidget class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used by the widget.</param>
        /// <param name="text">The displayed text.</param>
        /// <param name="font">The font used to display the text.</param>
        /// <param name="foregroundColor">An optional foreground color override.</param>
        /// <param name="backgroundColor">An optional background color override.</param>
        /// <param name="horizontalAlign">The horizontal text alignment.</param>
        /// <param name="verticalAlign">The vertical text alignment.</param>
        /// <param name="autoSize">Whether to automatically size the widget.</param>
        public LabelWidget(
            IDrawingContext drawingContext,
            string text,
            Font font,
            Color4? foregroundColor = null,
            Color4? backgroundColor = null,
            HorizontalTextAlignment horizontalAlign = HorizontalTextAlignment.Leading,
            VerticalTextAlignment verticalAlign = VerticalTextAlignment.Top,
            bool autoSize = false)
            : base(drawingContext)
        {
            Text = text;
            Font = font;

            _foregroundColor = foregroundColor;
            _backgroundColor = backgroundColor;

            HorizontalAlignment = horizontalAlign;
            VerticalAlignment = verticalAlign;

            AutoSize = autoSize;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Updates the widget dimensions when automatic sizing is enabled.
        /// </summary>
        private void UpdateAutoSize()
        {
            if (!_autoSize || Font == null)
                return;

            var size = Font.MeasureText(Text);

            Width = size.Width;
            Height = size.Height;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible)
                return;

            DrawBackground();
            DrawBorder();
            DrawTextContent();

            base.Draw();
        }
    }
}
