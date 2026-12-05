using Vortice.Mathematics;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Defines the visual appearance of the REDaemon user interface.
    /// </summary>
    public sealed class Style
    {
        /// <summary>
        ///     Gets or sets the default font used by widgets.
        /// </summary>
        public Font? Font { get; set; }

        /// <summary>
        ///     Gets or sets the default foreground color.
        /// </summary>
        public Color4 Foreground { get; set; } = new Color4(0.88f, 0.88f, 0.88f, 1.0f);

        /// <summary>
        ///     Gets or sets the default background color.
        /// </summary>
        public Color4 Background { get; set; } = new Color4(0.075f, 0.075f, 0.085f, 1.0f);

        /// <summary>
        ///     Gets or sets the hover-state color.
        /// </summary>
        public Color4 Hover { get; set; } = new Color4(0.18f, 0.18f, 0.20f, 1.0f);

        /// <summary>
        ///     Gets or sets the clicked or pressed-state color.
        /// </summary>
        public Color4 Click { get; set; } = new Color4(0.48f, 0.08f, 0.10f, 1.0f);

        /// <summary>
        ///     Gets or sets the disabled-state color.
        /// </summary>
        public Color4 Disabled { get; set; } = new Color4(0.38f, 0.38f, 0.40f, 1.0f);

        /// <summary>
        ///     Gets or sets the default border color.
        /// </summary>
        public Color4 Border { get; set; } = new Color4(0.22f, 0.22f, 0.24f, 1.0f);

        /// <summary>
        ///     Gets or sets the highlight color used for beveled edges.
        /// </summary>
        public Color4 BorderHighlight { get; set; } = new Color4(0.48f, 0.48f, 0.50f, 1.0f);

        /// <summary>
        ///     Gets or sets the shadow color used for beveled edges.
        /// </summary>
        public Color4 BorderShadow { get; set; } = new Color4(0.025f, 0.025f, 0.03f, 1.0f);
    }
}
