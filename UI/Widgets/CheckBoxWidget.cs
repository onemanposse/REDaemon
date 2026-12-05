using Vortice.Mathematics;

using REDaemon.UI.Input;
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Represents an interactive checkbox widget.
    /// </summary>
    public class CheckBoxWidget : Widget, IMouseInput, IKeyboardInput, IFocusable
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private Color4? _foregroundColor;
        private Color4? _backgroundColor;
        private Color4? _borderColor;
        private Color4? _checkMarkColor;
        private Color4? _hoverBackgroundColor;
        private Color4? _pressedBackgroundColor;
        private Color4? _disabledForegroundColor;

        private bool _isHovered;
        private bool _isPressed;
        private bool _spacePressed;
        private bool _isChecked;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets whether the checkbox is checked.
        /// </summary>
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value)
                    return;

                _isChecked = value;
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        ///     Gets or sets the size of the checkbox indicator.
        /// </summary>
        public float CheckBoxSize { get; set; } = 16.0f;

        /// <summary>
        ///     Gets or sets the spacing between the indicator and label.
        /// </summary>
        public float Spacing { get; set; } = 6.0f;

        /// <summary>
        ///     Gets or sets the checkbox label.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the checkbox font.
        /// </summary>
        public Resources.Font? Font { get; set; }

        /// <summary>
        ///     Gets or sets the foreground color.
        /// </summary>
        public Color4 ForegroundColor
        {
            get => _foregroundColor ?? ActiveStyle?.Foreground ?? PrefabColors.Black;
            set => _foregroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the indicator background color.
        /// </summary>
        public Color4 BackgroundColor
        {
            get => _backgroundColor ?? ActiveStyle?.Background ?? PrefabColors.Transparent;
            set => _backgroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the indicator border color.
        /// </summary>
        public Color4 BorderColor
        {
            get => _borderColor ?? ActiveStyle?.Border ?? PrefabColors.Black;
            set => _borderColor = value;
        }

        /// <summary>
        ///     Gets or sets the checkmark color.
        /// </summary>
        public Color4 CheckMarkColor
        {
            get => _checkMarkColor ?? ActiveStyle?.Foreground ?? PrefabColors.Black;
            set => _checkMarkColor = value;
        }

        /// <summary>
        ///     Gets or sets the indicator background color while hovered.
        /// </summary>
        public Color4 HoverBackgroundColor
        {
            get => _hoverBackgroundColor ?? ActiveStyle?.Hover ?? PrefabColors.Transparent;
            set => _hoverBackgroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the indicator background color while pressed.
        /// </summary>
        public Color4 PressedBackgroundColor
        {
            get => _pressedBackgroundColor ?? ActiveStyle?.Click ?? PrefabColors.Transparent;
            set => _pressedBackgroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the foreground color while disabled.
        /// </summary>
        public Color4 DisabledForegroundColor
        {
            get => _disabledForegroundColor ?? ActiveStyle?.Disabled ?? PrefabColors.Black;
            set => _disabledForegroundColor = value;
        }

        /// <summary>
        ///     Gets or sets the thickness of the indicator bevel.
        /// </summary>
        public float BevelThickness { get; set; } = 1.0f;

        /// <summary>
        ///     Gets whether the pointer is hovering over the checkbox.
        /// </summary>
        public bool IsHovered => _isHovered;

        /// <summary>
        ///     Gets whether the checkbox is currently pressed.
        /// </summary>
        public bool IsPressed => _isPressed;

        /// <inheritdoc />
        public bool CanFocus { get; set; } = true;

        /// <inheritdoc />
        public bool IsFocused { get; private set; } = false;

        /// <summary>
        ///     Occurs when the checked state changes.
        /// </summary>
        public event EventHandler? CheckedChanged;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the CheckBoxWidget class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used by the widget.</param>
        /// <param name="text">The checkbox label.</param>
        /// <param name="font">The font used to draw the label.</param>
        public CheckBoxWidget(
            IDrawingContext drawingContext,
            string text,
            Resources.Font font)
            : base(drawingContext)
        {
            Text = text;
            Font = font;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Toggles the checked state of the checkbox.
        /// </summary>
        protected virtual void Toggle()
        {
            if (!Enabled)
                return;

            IsChecked = !IsChecked;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible)
                return;

            if (DrawingContext is null || Font is null)
                return;

            float indicatorY = Y + (Height - CheckBoxSize) / 2.0f;

            Rect indicatorBounds = new Rect(
                X,
                indicatorY,
                CheckBoxSize,
                CheckBoxSize);

            Color4 foreground = Enabled
                ? ForegroundColor
                : DisabledForegroundColor;

            Color4 background = _isPressed
                ? PressedBackgroundColor
                : _isHovered
                    ? HoverBackgroundColor
                    : BackgroundColor;

            DrawingContext.FillRectangle(indicatorBounds, background);

            float bevel = BevelThickness;

            if (bevel < 0.0f)
                bevel = 0.0f;

            float halfBevel = bevel * 0.5f;

            Color4 highlight = ActiveStyle?.BorderHighlight ?? PrefabColors.White;
            Color4 shadow = ActiveStyle?.BorderShadow ?? PrefabColors.Black;

            bool recessed = _isPressed || IsChecked;

            Color4 topLeft = recessed ? shadow : highlight;
            Color4 bottomRight = recessed ? highlight : shadow;

            if (bevel > 0.0f)
            {
                float left = indicatorBounds.X + halfBevel;
                float top = indicatorBounds.Y + halfBevel;
                float right = indicatorBounds.Right - halfBevel;
                float bottom = indicatorBounds.Bottom - halfBevel;

                DrawingContext.DrawLine(
                    new Vector2(left, top),
                    new Vector2(right, top),
                    topLeft,
                    bevel);

                DrawingContext.DrawLine(
                    new Vector2(left, top),
                    new Vector2(left, bottom),
                    topLeft,
                    bevel);

                DrawingContext.DrawLine(
                    new Vector2(left, bottom),
                    new Vector2(right, bottom),
                    bottomRight,
                    bevel);

                DrawingContext.DrawLine(
                    new Vector2(right, top),
                    new Vector2(right, bottom),
                    bottomRight,
                    bevel);
            }

            DrawingContext.DrawRectangle(
                indicatorBounds,
                BorderColor,
                1.0f);

            if (IsChecked)
            {
                float inset = CheckBoxSize * 0.25f;

                Vector2 checkStart = new Vector2(
                    X + inset,
                    indicatorY + CheckBoxSize * 0.52f);

                Vector2 checkMiddle = new Vector2(
                    X + CheckBoxSize * 0.43f,
                    indicatorY + CheckBoxSize * 0.72f);

                Vector2 checkEnd = new Vector2(
                    X + CheckBoxSize * 0.80f,
                    indicatorY + CheckBoxSize * 0.30f);

                DrawingContext.DrawLine(
                    checkStart,
                    checkMiddle,
                    CheckMarkColor,
                    2.0f);

                DrawingContext.DrawLine(
                    checkMiddle,
                    checkEnd,
                    CheckMarkColor,
                    2.0f);
            }

            Rect textBounds = new Rect(
                X + CheckBoxSize + Spacing,
                Y,
                Width - CheckBoxSize - Spacing,
                Height);

            DrawingContext.DrawText(
                Text,
                textBounds,
                Font,
                foreground,
                HorizontalTextAlignment.Leading,
                VerticalTextAlignment.Center);

            base.Draw();
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnMouseEnter(MouseEventArgs args)
        {
            if (!Enabled)
                return;

            _isHovered = true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnMouseLeave(MouseEventArgs args)
        {
            _isHovered = false;
            _isPressed = false;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnMousePressed(MouseEventArgs args)
        {
            if (!Enabled)
                return;

            _isPressed = true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnMouseReleased(MouseEventArgs args)
        {
            _isPressed = false;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnMouseMove(MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnMouseWheel(MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnClick(Input.MouseEventArgs args)
        {
            Toggle();
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnDoubleClick(Input.MouseEventArgs args) { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnKeyDown(KeyboardEventArgs args)
        {
            if (!Enabled || args.IsRepeat)
                return;

            switch (args.KeyCode)
            {
                case VirtualKey.Enter:
                    Toggle();
                    break;

                case VirtualKey.Space:
                    _spacePressed = true;
                    _isPressed = true;
                    break;
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public void OnKeyUp(KeyboardEventArgs args)
        {
            if (args.KeyCode != VirtualKey.Space || !_spacePressed)
                return;

            _spacePressed = false;
            _isPressed = false;

            Toggle();
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void OnFocusGained()
        {
            IsFocused = true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void OnFocusLost()
        {
            IsFocused = false;
        }
    }
}
