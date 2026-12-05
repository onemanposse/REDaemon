using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Defines a geometric primitive.
    /// </summary>
    public interface IGeometryPrimitive
    {
        /// <summary>
        ///     Draws the geometry using the given drawing context.
        /// </summary>
        /// <param name="context">The drawing context used to render the geometry.</param>
        void Draw(IDrawingContext context);
    }
}
