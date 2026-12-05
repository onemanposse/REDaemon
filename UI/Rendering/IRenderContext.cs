using Vortice.Mathematics;

namespace REDaemon.UI.Rendering
{
    /// <summary>
    ///     Defines the contract for a rendering context used by the UI system.
    /// </summary>
    public interface IRenderContext : IDrawingContext
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets whether the rendering context is currently rendering a frame.
        /// </summary>
        bool IsDrawing { get; }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Attaches the renderer to a native window handle.
        /// </summary>
        /// <param name="handle">The native window handle.</param>
        /// <param name="size">The initial client-area size.</param>
        void Attach(IntPtr handle, SizeI size);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Detaches the renderer from its current window handle.
        /// </summary>
        void Detach();

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Resizes the render target to match the client area.
        /// </summary>
        /// <param name="size">The new client-area size.</param>
        void Resize(SizeI size);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Begins a new rendering frame.
        /// </summary>
        bool BeginFrame();

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Completes the current rendering frame.
        /// </summary>
        void EndFrame();

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Clears the rendering surface.
        /// </summary>
        void Clear(Color4 color);
    }
}
