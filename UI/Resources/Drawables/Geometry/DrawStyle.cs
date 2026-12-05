namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Specifies how a drawable shape is rendered.
    /// </summary>
    /// <remarks>A shape can be filled, outlined, or both.</remarks>
    [Flags]
    public enum DrawStyle
    {
        None           = 0,
        Fill           = 0x1,
        Outline        = 0x2,
        FillAndOutline = Fill | Outline
    }
}
