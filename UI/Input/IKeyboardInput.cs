namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Defines a widget that can receive keyboard input.
    /// </summary>
    public interface IKeyboardInput
    {
        /// <summary>
        ///     Occurs when a keyboard key is pressed while the widget has focus.
        /// </summary>
        void OnKeyDown(KeyboardEventArgs args);

        /// <summary>
        ///     Occurs when a keyboard key is released while the widget has focus.
        /// </summary>
        void OnKeyUp(KeyboardEventArgs args);
    }
}
