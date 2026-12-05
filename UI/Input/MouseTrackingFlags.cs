namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Specifies native mouse tracking flags.
    /// </summary>
    [Flags]
    public enum MouseTrackingFlags : uint
    {
        Leave = 0x00000002,
        Hover = 0x00000001,
        Cancel = 0x80000000
    }
}
