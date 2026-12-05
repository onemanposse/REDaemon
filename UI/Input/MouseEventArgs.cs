namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Provides data for mouse input events.
    /// </summary>
    public sealed class MouseEventArgs : EventArgs
    {
        /// <summary>
        ///     Gets the horizontal mouse coordinate.
        /// </summary>
        public float X { get; }

        /// <summary>
        ///     Gets the vertical mouse coordinate.
        /// </summary>
        public float Y { get; }

        /// <summary>
        ///     Gets the mouse button associated with the event.
        /// </summary>
        public MouseButton Button { get; }

        /// <summary>
        ///     Gets the change in wheel scroll.
        /// </summary>
        public float WheelDelta { get; }

        /// <summary>
        ///     Gets the current keyboard modifiers.
        /// </summary>
        public KeyModifiers Modifiers
        {
            get;
        }

        /// <summary>
        ///     Initializes a new instance of the MouseEventArgs class.
        /// </summary>
        public MouseEventArgs(
            float x,
            float y,
            MouseButton button = MouseButton.None,
            float wheelDelta = 0f,
            KeyModifiers modifiers = KeyModifiers.None)
        {
            X = x;
            Y = y;
            Button     = button;
            WheelDelta = wheelDelta;
            Modifiers  = modifiers;
        }
    }
}
