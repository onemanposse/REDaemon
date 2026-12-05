using REDaemon.UI.Input;
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Defines the visual presentation style of a radio button.
    /// </summary>
    public enum RadioButtonStyle
    {
        /// <summary>
        ///     Displays a standard radio mark and label.
        /// </summary>
        Standard,

        /// <summary>
        ///     Displays a label without a radio mark.
        /// </summary>
        Label,

        /// <summary>
        ///     Displays a custom drawable instead of a label or radio mark.
        /// </summary>
        Image
    }

    //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    /// <summary>
    ///     Represents a radio button that can participate in a radio button group.
    /// </summary>
    public class RadioButtonWidget : StyledWidget, IKeyboardInput
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private bool _isSelected;
        private IDrawableSource? _image;


        //==================================================================================================
        // Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the radio button group to which this button belongs.
        /// </summary>
        public RadioButtonGroup? Group { get; internal set; }

        /// <summary>
        ///     Gets whether this radio button is selected.
        /// </summary>
        public bool IsSelected => _isSelected;

        /// <summary>
        ///     Gets or sets the visual presentation style.
        /// </summary>
        public RadioButtonStyle Style { get; set; }

        /// <summary>
        ///     Gets or sets the drawable used by the Image presentation style.
        /// </summary>
        public IDrawableSource? Image
        {
            get => _image;
            set => _image = value;
        }


        //==================================================================================================
        // Events
        //==================================================================================================

        /// <summary>
        ///     Occurs when this radio button becomes selected.
        /// </summary>
        public event EventHandler? Selected;


        //==================================================================================================
        // Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the RadioButtonWidget class.
        /// </summary>
        /// <param name="drawingContext">The drawing context used by the widget.</param>
        /// <param name="group">The optional group to which this button belongs.</param>
        public RadioButtonWidget(
            IDrawingContext drawingContext,
            RadioButtonGroup? group = null)
            : base(drawingContext)
        {
            CanFocus = true;

            if (group is not null)
                group.Add(this);
        }


        //==================================================================================================
        // Methods
        //==================================================================================================

        /// <summary>
        ///     Changes the selection state of this radio button.
        /// </summary>
        /// <param name="selected">The new selection state.</param>
        internal void SetSelected(bool selected)
        {
            if (_isSelected == selected)
                return;

            _isSelected = selected;

            if (selected)
                Selected?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        ///     Selects this radio button through its group.
        /// </summary>
        public void Select()
        {
            Group?.Select(this);
        }

        /// <inheritdoc />
        public void OnKeyDown(KeyboardEventArgs args)
        {
            if (!Enabled || !CanFocus || args.IsRepeat)
                return;

            if (args.KeyCode == VirtualKey.Space)
                Select();
        }

        /// <inheritdoc />
        public void OnKeyUp(KeyboardEventArgs args)
        {
        }

        /// <inheritdoc />
        public override void OnClick(MouseEventArgs args)
        {
            if (Enabled)
                Select();
        }
    }
}
