namespace REDaemon.UI
{
    /// <summary>
    ///     Represents an object that can be rendered.
    /// </summary>
    public interface IDrawable
    {
        /// <summary>
        ///     Gets or sets whether the current object is visible.
        /// </summary>
        bool Visible { get; set; }

        /// <summary>
        ///     Draws the current object.
        /// </summary>
        void Draw();
    }
}
