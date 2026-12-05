namespace REDaemon.UI.Widgets
{
    public interface IWidget : IDrawable, IUpdatable
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the parent widget.
        /// </summary>
        IWidget? Parent { get; set; }

        /// <summary>
        ///     Gets the collection of child widgets.
        /// </summary>
        WidgetCollection Children { get; }

        /// <summary>
        ///     Gets or sets the horizontal position relative to the parent.
        /// </summary>
        float X { get; set; }

        /// <summary>
        ///     Gets or sets the vertical position relative to the parent.
        /// </summary>
        float Y { get; set; }

        /// <summary>
        ///     Gets or sets the width of the widget.
        /// </summary>
        float Width { get; set; }

        /// <summary>
        ///     Gets or sets the height of the widget.
        /// </summary>
        float Height { get; set; }
    }
}
