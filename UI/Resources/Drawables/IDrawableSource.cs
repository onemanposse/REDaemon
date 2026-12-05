using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Defines an object that can render itself using a drawing context.
    /// </summary>
    public interface IDrawableSource
    {
        /// <summary>
        ///     Draws the drawable within the specified bounds.
        /// </summary>
        void Draw(IDrawingContext context, Rect bounds);
    }
}
