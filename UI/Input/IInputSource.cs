
namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Defines an object that provides user input events.
    /// </summary>
    public interface IInputSource
    {
        /// <summary>
        ///     Occurs when the mouse pointer enters the input area.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseEntered;

        /// <summary>
        ///     Occurs when the mouse pointer leaves the input area.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseLeft;

        /// <summary>
        ///     Occurs when the mouse pointer moves.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseMoved;

        /// <summary>
        ///     Occurs when a mouse button is pressed.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseButtonDown;

        /// <summary>
        ///     Occurs when a mouse button is released.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseButtonUp;

        /// <summary>
        ///     Occurs when the vertical mouse wheel is scrolled.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseWheelScrolled;

        /// <summary>
        ///     Occurs when the horizontal mouse wheel is scrolled.
        /// </summary>
        event EventHandler<MouseEventArgs>? MouseHorizontalWheelScrolled;

        //- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

        /// <summary>
        ///     Occurs when a keyboard key is pressed.
        /// </summary>
        event EventHandler<KeyboardEventArgs>? KeyDown;

        /// <summary>
        ///     Occurs when a keyboard key is released.
        /// </summary>
        event EventHandler<KeyboardEventArgs>? KeyUp;
    }
}
