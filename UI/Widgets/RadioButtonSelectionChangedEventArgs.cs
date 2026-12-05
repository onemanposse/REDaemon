namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Provides data for a radio button group's selection-changed event.
    /// </summary>
    public sealed class RadioButtonSelectionChangedEventArgs : EventArgs
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the button that was previously selected, or null if none was selected.
        /// </summary>
        public RadioButtonWidget? PreviousButton { get; }

        /// <summary>
        ///     Gets the newly selected button, or null if the selection was cleared.
        /// </summary>
        public RadioButtonWidget? SelectedButton { get; }


        //==================================================================================================
        //  Constructors
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the RadioButtonSelectionChangedEventArgs class.
        /// </summary>
        /// <param name="previousButton">The previously selected button.</param>
        /// <param name="selectedButton">The newly selected button.</param>
        public RadioButtonSelectionChangedEventArgs(
            RadioButtonWidget? previousButton,
            RadioButtonWidget? selectedButton)
        {
            PreviousButton = previousButton;
            SelectedButton = selectedButton;
        }
    }
}
