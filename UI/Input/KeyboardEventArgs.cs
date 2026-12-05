namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Provides data for keyboard input events.
    /// </summary>
    public sealed class KeyboardEventArgs : EventArgs
    {
        /// <summary>
        ///     Gets the virtual key code.
        /// </summary>
        public VirtualKey KeyCode
        {
            get;
        }

        /// <summary>
        ///     Gets the current keyboard modifiers.
        /// </summary>
        public KeyModifiers Modifiers
        {
            get;
        }

        /// <summary>
        ///     Gets whether the key event is a repeated key press.
        /// </summary>
        public bool IsRepeat
        {
            get;
        }

        /// <summary>
        ///     Initializes a new instance of the KeyboardEventArgs class.
        /// </summary>
        public KeyboardEventArgs(
            VirtualKey keyCode,
            KeyModifiers modifiers = KeyModifiers.None,
            bool isRepeat = false)
        {
            KeyCode   = keyCode;
            Modifiers = modifiers;
            IsRepeat  = isRepeat;
        }
    }
}
