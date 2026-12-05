using REDaemon.UI.Input;
using REDaemon.UI.Rendering;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Represents an interactive button widget.
    /// </summary>
    public class ButtonWidget : StyledWidget, IKeyboardInput
    {
        private bool _spacePressed;

        /// <summary>
        ///     Occurs when the button is clicked.
        /// </summary>
        public event EventHandler? Click;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ButtonWidget"/> class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used to render the button.</param>
        /// <param name="text">The text displayed by the button.</param>
        /// <param name="font">The font used to render the text.</param>
        public ButtonWidget(
            IDrawingContext drawingContext,
            string text,
            Font? font = null)
            : base(drawingContext)
        {
            Text = text;
            Font = font;

            CanFocus            = true;
            BorderThickness     = 1.0f;
            BeveledBorder       = true;
            HorizontalAlignment = HorizontalTextAlignment.Center;
            VerticalAlignment   = VerticalTextAlignment.Center;
        }

        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible)
                return;

            DrawBackground();
            DrawBorder(recessed: IsPressed);
            DrawTextContent();

            base.Draw();
        }

        /// <summary>
        ///     Raises the <see cref="Click"/> event.
        /// </summary>
        protected virtual void OnClick()
        {
            if (!Enabled)
                return;

            Click?.Invoke(this, EventArgs.Empty);
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override void OnClick(MouseEventArgs args)
        {
            OnClick();
        }

        /// <inheritdoc/>
        public void OnKeyDown(KeyboardEventArgs args)
        {
            if (!Enabled || args.IsRepeat)
                return;

            if (args.KeyCode == VirtualKey.Enter)
            {
                OnClick();
            }
            else if (args.KeyCode == VirtualKey.Space)
            {
                _spacePressed = true;
            }
        }

        /// <inheritdoc/>
        public void OnKeyUp(KeyboardEventArgs args)
        {
            if (args.KeyCode != VirtualKey.Space || !_spacePressed)
                return;

            _spacePressed = false;

            if (Enabled && IsFocused)
                OnClick();
        }

        /// <inheritdoc/>
        public override void OnFocusLost()
        {
            base.OnFocusLost();
            _spacePressed = false;
        }
    }
}
