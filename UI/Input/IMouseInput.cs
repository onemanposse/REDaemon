namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Defines a widget that can respond to mouse input.
    /// </summary>
    public interface IMouseInput
    {
        /// <summary>
        ///     Occurs when the mouse pointer enters the widget.
        /// </summary>
        void OnMouseEnter(MouseEventArgs args);

        /// <summary>
        ///     Occurs when the mouse pointer leaves the widget.
        /// </summary>
        void OnMouseLeave(MouseEventArgs args);

        /// <summary>
        ///     Occurs when a mouse button is pressed over the widget.
        /// </summary>
        void OnMousePressed(MouseEventArgs args);

        /// <summary>
        ///     Occurs when a mouse button is released over the widget.
        /// </summary>
        void OnMouseReleased(MouseEventArgs args);

        /// <summary>
        ///     Occurs when a mouse moves inside the widget.
        /// </summary>
        void OnMouseMove(MouseEventArgs args);

        /// <summary>
        ///     Occurs when the mouse wheel is scrolled inside the widget.
        /// </summary>
        void OnMouseWheel(MouseEventArgs args);

        /// <summary>
        ///     Occurs when the widget is clicked.
        /// </summary>
        void OnClick(MouseEventArgs args);

        /// <summary>
        ///     Occurs when the widget is double-clicked.
        /// </summary>
        void OnDoubleClick(MouseEventArgs args);
    }
}
