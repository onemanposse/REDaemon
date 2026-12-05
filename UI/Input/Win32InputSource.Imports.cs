namespace REDaemon.UI.Input
{
    public partial class Win32InputSource
    {
        //==================================================================================================
        //  Native Structures
        //==================================================================================================

        /// <summary>
        ///     Represents a native Windows point.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct Point
        {
            public int X;
            public int Y;
        }

        /// <summary>
        ///     Represents the native TRACKMOUSEEVENT structure.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct TrackMouseEventData
        {
            public uint Size;
            public MouseTrackingFlags Flags;
            public IntPtr Handle;
            public uint HoverTime;
        }


        //==================================================================================================
        //  Native Delegates
        //==================================================================================================

        /// <summary>
        ///     Represents a native Windows subclass procedure.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate IntPtr SubclassProcedure(
            IntPtr handle,
            uint message,
            UIntPtr wParam,
            IntPtr lParam,
            UIntPtr subclassId,
            UIntPtr referenceData);


        //==================================================================================================
        //  Native Methods
        //==================================================================================================

        /// <summary>
        ///     Determines whether a window handle identifies an existing window.
        /// </summary>
        [LibraryImport("user32.dll", EntryPoint = "IsWindow")]
        private static partial int IsWindow(IntPtr handle);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Retrieves the thread identifier of the specified window.
        /// </summary>
        [LibraryImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
        private static partial uint GetWindowThreadProcessId(
            IntPtr handle,
            IntPtr processId);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Retrieves the identifier of the calling thread.
        /// </summary>
        [LibraryImport("kernel32.dll", EntryPoint = "GetCurrentThreadId")]
        private static partial uint GetCurrentThreadId();

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Retrieves the current cursor position in screen coordinates.
        /// </summary>
        [LibraryImport("user32.dll", EntryPoint = "GetCursorPos")]
        private static partial int GetCursorPos(out Point position);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Converts screen coordinates into client coordinates.
        /// </summary>
        [LibraryImport("user32.dll", EntryPoint = "ScreenToClient")]
        private static partial int ScreenToClient(
            IntPtr handle,
            ref Point position);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Retrieves the current state of a virtual key.
        /// </summary>
        [LibraryImport("user32.dll", EntryPoint = "GetKeyState")]
        private static partial short GetKeyState(int virtualKey);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Requests notification when the mouse leaves a window.
        /// </summary>
        [LibraryImport("user32.dll", EntryPoint = "TrackMouseEvent", SetLastError = true)]
        private static partial int TrackMouseEvent(ref TrackMouseEventData tracking);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Adds a subclass procedure to an existing window.
        /// </summary>
        [LibraryImport("comctl32.dll", EntryPoint = "SetWindowSubclass", SetLastError = true)]
        private static partial int SetWindowSubclass(
            IntPtr handle,
            IntPtr procedure,
            UIntPtr subclassId,
            UIntPtr referenceData);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes a subclass procedure from an existing window.
        /// </summary>
        [LibraryImport("comctl32.dll", EntryPoint = "RemoveWindowSubclass", SetLastError = true)]
        private static partial int RemoveWindowSubclass(
            IntPtr handle,
            IntPtr procedure,
            UIntPtr subclassId);

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Passes a message to the next procedure in the subclass chain.
        /// </summary>
        [LibraryImport("comctl32.dll", EntryPoint = "DefSubclassProc")]
        private static partial IntPtr DefSubclassProc(
            IntPtr handle,
            uint message,
            UIntPtr wParam,
            IntPtr lParam);
    }
}
