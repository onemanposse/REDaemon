namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Defines a widget that can receive keyboard focus.
    /// </summary>
    public interface IFocusable
    {
        /// <summary>
        ///     Occurs when the widget requests keyboard focus.
        /// </summary>
        event EventHandler? FocusRequested;

        /// <summary>
        ///     Gets whether the widget can receive keyboard focus.
        /// </summary>
        bool CanFocus { get; }

        /// <summary>
        ///     Gets whether the widget currently has keyboard focus.
        /// </summary>
        bool IsFocused { get; }

        /// <summary>
        ///     Occurs when the widget receives keyboard focus.
        /// </summary>
        void OnFocusGained();

        /// <summary>
        ///     Occurs when the widget loses keyboard focus.
        /// </summary>
        void OnFocusLost();
    }
}
