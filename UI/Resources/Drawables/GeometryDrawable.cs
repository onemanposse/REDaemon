using Vortice.Mathematics;

using REDaemon.UI.Rendering;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Draws a collection of geometry primitives.
    /// </summary>
    public class GeometryDrawable : IDrawableSource
    {
        private readonly List<IGeometryPrimitive> _primitives = new List<IGeometryPrimitive>();

        //==================================================================================================
        // Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the number of geometry primitives in the collection.
        /// </summary>
        public int Count => _primitives.Count;

        //==================================================================================================
        // Methods
        //==================================================================================================

        /// <summary>
        ///     Adds a geometry primitive to the collection.
        /// </summary>
        /// <param name="primitive">The geometry primitive to add.</param>
        public void Add(IGeometryPrimitive primitive)
        {
            ArgumentNullException.ThrowIfNull(primitive);

            _primitives.Add(primitive);
        }

        /// <summary>
        ///     Removes all geometry primitives from the collection.
        /// </summary>
        public void Clear()
        {
            _primitives.Clear();
        }

        /// <inheritdoc />
        public void Draw(IDrawingContext context, Rect bounds)
        {
            ArgumentNullException.ThrowIfNull(context);

            foreach (IGeometryPrimitive primitive in _primitives)
                primitive.Draw(context);
        }
    }
}
