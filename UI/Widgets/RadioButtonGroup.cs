namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Manages the membership and selection state of a group of radio buttons.
    /// </summary>
    public class RadioButtonGroup
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly List<RadioButtonWidget> _buttons = new List<RadioButtonWidget>();
        private readonly ReadOnlyCollection<RadioButtonWidget> _readOnlyButtons;
        private RadioButtonWidget? _selectedButton;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the buttons belonging to this group.
        /// </summary>
        public IReadOnlyList<RadioButtonWidget> Buttons => _readOnlyButtons;

        /// <summary>
        ///     Gets the currently selected button, or null if no button is selected.
        /// </summary>
        public RadioButtonWidget? SelectedButton => _selectedButton;

        /// <summary>
        ///     Gets the number of buttons belonging to this group.
        /// </summary>
        public int Count => _buttons.Count;


        //==================================================================================================
        //  Events
        //==================================================================================================

        /// <summary>
        ///     Occurs when the selected button changes.
        /// </summary>
        public event EventHandler<RadioButtonSelectionChangedEventArgs>? SelectionChanged;


        //==================================================================================================
        //  Constructors
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the RadioButtonGroup class.
        /// </summary>
        public RadioButtonGroup()
        {
            _readOnlyButtons = _buttons.AsReadOnly();
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================
        //  Membership Methods
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Adds a radio button to the group.
        /// </summary>
        /// <param name="button">The button to add.</param>
        public void Add(RadioButtonWidget button)
        {
            ArgumentNullException.ThrowIfNull(button);

            if (_buttons.Contains(button))
                return;

            bool wasSelected = button.IsSelected;

            if (button.Group is not null)
                button.Group.Remove(button);

            _buttons.Add(button);
            button.Group = this;

            if (wasSelected)
                Select(button);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes a radio button from the group.
        /// </summary>
        /// <param name="button">The button to remove.</param>
        public void Remove(RadioButtonWidget button)
        {
            ArgumentNullException.ThrowIfNull(button);

            if (!_buttons.Remove(button))
                return;

            bool wasSelected = ReferenceEquals(_selectedButton, button);

            button.Group = null;
            button.SetSelected(false);

            if (!wasSelected)
                return;

            _selectedButton = null;

            SelectionChanged?.Invoke(
                this,
                new RadioButtonSelectionChangedEventArgs(button, null));
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes all buttons from the group and clears its selection.
        /// </summary>
        public void Clear()
        {
            if (_buttons.Count == 0)
                return;

            RadioButtonWidget? previous = _selectedButton;

            foreach (RadioButtonWidget button in _buttons)
            {
                button.Group = null;
                button.SetSelected(false);
            }

            _buttons.Clear();
            _selectedButton = null;

            if (previous is not null)
            {
                SelectionChanged?.Invoke(
                    this,
                    new RadioButtonSelectionChangedEventArgs(previous, null));
            }
        }

        //--------------------------------------------------------------------------------------------------
        //  Selection Methods
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Selects the specified button and deselects the previously selected button.
        /// </summary>
        /// <param name="button">The button to select.</param>
        /// <exception cref="ArgumentNullException">
        ///     The specified button is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     The specified button does not belong to this group.
        /// </exception>
        public void Select(RadioButtonWidget button)
        {
            ArgumentNullException.ThrowIfNull(button);

            if (!_buttons.Contains(button))
            {
                throw new ArgumentException(
                    "The button does not belong to this group.",
                    nameof(button));
            }

            if (ReferenceEquals(_selectedButton, button))
                return;

            RadioButtonWidget? previous = _selectedButton;

            previous?.SetSelected(false);

            _selectedButton = button;

            button.SetSelected(true);

            SelectionChanged?.Invoke(
                this,
                new RadioButtonSelectionChangedEventArgs(previous, button));
        }
    }
}
