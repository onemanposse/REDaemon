namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Specifies native Windows window messages.
    /// </summary>
    public enum WindowMessage : uint
    {
        NcDestroy = 0x0082,

        MouseMove = 0x0200,

        LeftButtonDown = 0x0201,
        LeftButtonUp = 0x0202,

        RightButtonDown = 0x0204,
        RightButtonUp = 0x0205,

        MiddleButtonDown = 0x0207,
        MiddleButtonUp = 0x0208,

        MouseWheel = 0x020A,

        XButtonDown = 0x020B,
        XButtonUp = 0x020C,

        MouseHorizontalWheel = 0x020E,

        MouseLeave = 0x02A3
    }
}
