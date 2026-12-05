using Vortice.Mathematics;

using REDaemon.UI.Input;
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Provides shared styling, visual state, and interaction state for widgets.
    /// </summary>
    public abstract class StyledWidget : Widget, IMouseInput
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private Color4? _foregroundColor;
        private Color4? _backgroundColor;
        private Color4? _borderColor;
        private Font? _font;

        private bool _isHovered;
        private bool _isPressed;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the text displayed by the widget.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the font used to render text.
        /// </summary>
        public Font? Font
        {
            get => _font ?? ActiveStyle?.Font;
            set => _font = value;
        }

        /// <summary>
        ///     Gets or sets the foreground color.
        /// </summary>
        public Color4 ForegroundColor
        {
            get => _foregroundColor ?? ActiveStyle?.Foreground ?? PrefabColors.Black;
            set => _foregroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the background color.
        /// </summary>
        public Color4 BackgroundColor
        {
            get => _backgroundColor ?? PrefabColors.Transparent;
            set => _backgroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the border color.
        /// </summary>
        public Color4 BorderColor
        {
            get => _borderColor ?? ActiveStyle?.Border ?? PrefabColors.Black;
            set => _borderColor = value;
        }

        /// <summary>
        ///     Gets or sets the border thickness.
        /// </summary>
        public float BorderThickness { get; set; }

        /// <summary>
        ///     Gets or sets whether the border is beveled.
        /// </summary>
        public bool BeveledBorder { get; set; }

        /// <summary>
        ///     Gets or sets the thickness of the bevel edges.
        /// </summary>
        public float BevelThickness { get; set; } = 1.0f;

        /// <summary>
        ///     Gets or sets the horizontal text alignment.
        /// </summary>
        public HorizontalTextAlignment HorizontalAlignment { get; set; }
            = HorizontalTextAlignment.Leading;

        /// <summary>
        ///     Gets or sets the vertical text alignment.
        /// </summary>
        public VerticalTextAlignment VerticalAlignment { get; set; }
            = VerticalTextAlignment.Top;

        /// <summary>
        ///     Gets whether the pointer is hovering over the widget.
        /// </summary>
        public bool IsHovered => _isHovered;

        /// <summary>
        ///     Gets whether the widget is currently pressed.
        /// </summary>
        public bool IsPressed => _isPressed;


        /// <summary>
        ///     Gets the foreground color for the current visual state.
        /// </summary>
        protected Color4 StateForegroundColor
        {
            get
            {
                if (!Enabled)
                    return ActiveStyle?.Disabled ?? PrefabColors.Black;

                return ForegroundColor;
            }
        }

        /// <summary>
        ///     Gets the background color for the current visual state.
        /// </summary>
        protected Color4 StateBackgroundColor
        {
            get
            {
                if (!Enabled)
                    return ActiveStyle?.Disabled ?? PrefabColors.Transparent;

                if (IsPressed)
                    return ActiveStyle?.Click ?? BackgroundColor;

                if (IsHovered)
                    return ActiveStyle?.Hover ?? BackgroundColor;

                return BackgroundColor;
            }
        }


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the <see cref="StyledWidget"/> class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used to render the widget.</param>
        protected StyledWidget(IDrawingContext drawingContext)
            : base(drawingContext)
        {
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================
        //  Drawing Methods
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Draws the widget background when it is not transparent.
        /// </summary>
        /// <param name="bounds">The bounds to draw within.</param>
        protected virtual void DrawBackground(Rect? bounds = null)
        {
            if (DrawingContext is null)
                return;

            Color4 background = StateBackgroundColor;

            if (background.A <= 0.0f)
                return;

            DrawingContext.FillRectangle(bounds ?? Bounds, background);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the widget border when its thickness is greater than zero.
        /// </summary>
        /// <param name="bounds">The bounds to draw within.</param>
        /// <param name="recessed">Whether the bevel should appear recessed.</param>
        protected virtual void DrawBorder(Rect? bounds = null, bool recessed = false)
        {
            if (DrawingContext is null || BorderThickness <= 0.0f || BorderColor.A <= 0.0f)
                return;

            Rect borderBounds = bounds ?? Bounds;

            if (!BeveledBorder)
            {
                DrawingContext.DrawRectangle(
                    borderBounds,
                    BorderColor,
                    BorderThickness);

                return;
            }

            if (borderBounds.Width <= 0.0f || borderBounds.Height <= 0.0f)
                return;

            float thickness = BevelThickness > 0.0f
                ? BevelThickness
                : BorderThickness;

            float halfThickness = thickness * 0.5f;

            Color4 highlight = ActiveStyle?.BorderHighlight ?? PrefabColors.White;
            Color4 shadow = ActiveStyle?.BorderShadow ?? PrefabColors.Black;

            Color4 topLeft = recessed ? shadow : highlight;
            Color4 bottomRight = recessed ? highlight : shadow;

            float left = borderBounds.X + halfThickness;
            float top = borderBounds.Y + halfThickness;
            float right = borderBounds.Right - halfThickness;
            float bottom = borderBounds.Bottom - halfThickness;

            DrawingContext.DrawRectangle(
                borderBounds,
                BorderColor,
                BorderThickness);

            DrawingContext.DrawLine(
                new Vector2(left, top),
                new Vector2(right, top),
                topLeft,
                thickness);

            DrawingContext.DrawLine(
                new Vector2(left, top),
                new Vector2(left, bottom),
                topLeft,
                thickness);

            DrawingContext.DrawLine(
                new Vector2(left, bottom),
                new Vector2(right, bottom),
                bottomRight,
                thickness);

            DrawingContext.DrawLine(
                new Vector2(right, top),
                new Vector2(right, bottom),
                bottomRight,
                thickness);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the widget text when a font and nonempty text are available.
        /// </summary>
        /// <param name="bounds">The bounds to draw within.</param>
        protected virtual void DrawTextContent(Rect? bounds = null)
        {
            if (DrawingContext is null || Font is null || string.IsNullOrEmpty(Text) || StateForegroundColor.A <= 0.0f)
                return;

            DrawingContext.DrawText(
                this.Text,
                bounds ?? this.Bounds,
                this.Font,
                this.StateForegroundColor,
                this.HorizontalAlignment,
                this.VerticalAlignment);
        }

        //--------------------------------------------------------------------------------------------------
        //  Input Event Handlers
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public virtual void OnClick(MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnDoubleClick(MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnMouseEnter(MouseEventArgs args)
        {
            _isHovered = true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnMouseLeave(MouseEventArgs args)
        {
            _isHovered = false;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnMousePressed(MouseEventArgs args)
        {
            _isPressed = true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnMouseReleased(MouseEventArgs args)
        {
            _isPressed = false;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnMouseMove(MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnMouseWheel(MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public override void OnFocusLost()
        {
            base.OnFocusLost();

            _isPressed = false;
        }
    }
}
