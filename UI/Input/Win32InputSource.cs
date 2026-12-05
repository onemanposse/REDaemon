namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Receives mouse input from a native Windows window.
    /// </summary>
    public sealed partial class Win32InputSource : IInputSource, IDisposable
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private static int _nextSubclassId;

        private readonly SubclassProcedure _subclassProcedure;
        private readonly IntPtr _subclassProcedurePointer;
        private readonly UIntPtr _subclassId;

        private IntPtr _handle;
        private uint _threadId;

        private bool _trackingMouse;
        private bool _disposed;

        private Point _lastPosition;


        //==================================================================================================
        //  Events
        //==================================================================================================

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseEntered;

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseLeft;

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseMoved;

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseButtonDown;

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseButtonUp;

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseWheelScrolled;

        /// <inheritdoc />
        public event EventHandler<MouseEventArgs>? MouseHorizontalWheelScrolled;

        /// <inheritdoc />
        public event EventHandler<KeyboardEventArgs>? KeyDown;

        /// <inheritdoc />
        public event EventHandler<KeyboardEventArgs>? KeyUp;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the handle of the attached window.
        /// </summary>
        public IntPtr Handle
        {
            get
            {
                return _handle;
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets a value indicating whether the input source is attached to a window.
        /// </summary>
        public bool IsAttached
        {
            get
            {
                return _handle != IntPtr.Zero;
            }
        }


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the Win32InputSource class.
        /// </summary>
        public Win32InputSource()
        {
            _subclassProcedure = WindowProcedure;
            _subclassProcedurePointer = Marshal.GetFunctionPointerForDelegate(_subclassProcedure);

            uint subclassId = unchecked((uint)Interlocked.Increment(ref _nextSubclassId));

            if (subclassId == 0)
            {
                subclassId = unchecked((uint)Interlocked.Increment(ref _nextSubclassId));
            }

            _subclassId = new UIntPtr(subclassId);
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================
        //  Attachment
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Attaches the input source to an existing native window.
        /// </summary>
        /// <param name="handle">The handle of the window to observe.</param>
        public void Attach(IntPtr handle)
        {
            ThrowIfDisposed();

            if (handle == IntPtr.Zero)
            {
                throw new ArgumentException(
                    "The window handle cannot be zero.",
                    nameof(handle));
            }

            if (_handle != IntPtr.Zero)
            {
                if (_handle == handle)
                {
                    return;
                }

                throw new InvalidOperationException(
                    "The input source is already attached to a window.");
            }

            uint currentThreadId = GetCurrentThreadId();
            uint windowThreadId = GetWindowThreadProcessId(handle, IntPtr.Zero);

            if (windowThreadId == 0)
            {
                throw new ArgumentException(
                    "The specified handle does not identify a valid window.",
                    nameof(handle));
            }

            if (windowThreadId != currentThreadId)
            {
                throw new InvalidOperationException(
                    "The input source must be attached on the window's owning thread.");
            }

            if (SetWindowSubclass(
                handle,
                _subclassProcedurePointer,
                _subclassId,
                UIntPtr.Zero) == 0)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            _handle = handle;
            _threadId = currentThreadId;
            _trackingMouse = false;
            _lastPosition = default;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Detaches the input source from its current window.
        /// </summary>
        public void Detach()
        {
            if (_handle == IntPtr.Zero)
            {
                return;
            }

            VerifyThread();

            IntPtr handle = _handle;

            if (RemoveWindowSubclass(
                handle,
                _subclassProcedurePointer,
                _subclassId) == 0)
            {
                if (IsWindow(handle) != 0)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            }

            ClearAttachment();
        }

        //--------------------------------------------------------------------------------------------------
        //  Window Procedure
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Processes messages received from the attached window.
        /// </summary>
        private IntPtr WindowProcedure(
            IntPtr handle,
            uint message,
            UIntPtr wParam,
            IntPtr lParam,
            UIntPtr subclassId,
            UIntPtr referenceData)
        {
            try
            {
                switch ((WindowMessage)message)
                {
                    case WindowMessage.MouseMove:
                        ProcessMouseMove(lParam);
                        break;

                    case WindowMessage.MouseLeave:
                        ProcessMouseLeave();
                        break;

                    case WindowMessage.LeftButtonDown:
                        ProcessMouseButton(lParam, MouseButton.Left, true);
                        break;

                    case WindowMessage.LeftButtonUp:
                        ProcessMouseButton(lParam, MouseButton.Left, false);
                        break;

                    case WindowMessage.RightButtonDown:
                        ProcessMouseButton(lParam, MouseButton.Right, true);
                        break;

                    case WindowMessage.RightButtonUp:
                        ProcessMouseButton(lParam, MouseButton.Right, false);
                        break;

                    case WindowMessage.MiddleButtonDown:
                        ProcessMouseButton(lParam, MouseButton.Middle, true);
                        break;

                    case WindowMessage.MiddleButtonUp:
                        ProcessMouseButton(lParam, MouseButton.Middle, false);
                        break;

                    case WindowMessage.XButtonDown:
                        if (ProcessXButton(lParam, wParam, true))
                        {
                            return new IntPtr(1);
                        }

                        break;

                    case WindowMessage.XButtonUp:
                        if (ProcessXButton(lParam, wParam, false))
                        {
                            return new IntPtr(1);
                        }

                        break;

                    case WindowMessage.MouseWheel:
                        ProcessMouseWheel(lParam, wParam, false);
                        break;

                    case WindowMessage.MouseHorizontalWheel:
                        ProcessMouseWheel(lParam, wParam, true);
                        break;

                    case WindowMessage.NcDestroy:
                        RemoveWindowSubclass(
                            handle,
                            _subclassProcedurePointer,
                            _subclassId);

                        ClearAttachment();

                        break;
                }
            }
            catch (Exception exception)
            {
                Trace.TraceError(
                    "Win32InputSource encountered an exception: {0}",
                    exception);
            }

            return DefSubclassProc(handle, message, wParam, lParam);
        }

        //--------------------------------------------------------------------------------------------------
        //  Mouse Processing
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Processes mouse movement messages.
        /// </summary>
        private void ProcessMouseMove(IntPtr lParam)
        {
            Point position = GetClientPosition(lParam);

            _lastPosition = position;

            if (!_trackingMouse)
            {
                TrackMouseEventData tracking = new TrackMouseEventData
                {
                    Size = (uint)Marshal.SizeOf<TrackMouseEventData>(),
                    Flags = MouseTrackingFlags.Leave,
                    Handle = _handle,
                    HoverTime = 0
                };

                if (TrackMouseEvent(ref tracking) != 0)
                {
                    _trackingMouse = true;

                    MouseEntered?.Invoke(
                        this,
                        CreateMouseEventArgs(position));
                }
            }

            MouseMoved?.Invoke(
                this,
                CreateMouseEventArgs(position));
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes mouse leave messages.
        /// </summary>
        private void ProcessMouseLeave()
        {
            _trackingMouse = false;

            Point position = GetCurrentClientPosition();

            _lastPosition = position;

            MouseLeft?.Invoke(
                this,
                CreateMouseEventArgs(position));
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes standard mouse button messages.
        /// </summary>
        private void ProcessMouseButton(
            IntPtr lParam,
            MouseButton button,
            bool pressed)
        {
            Point position = GetClientPosition(lParam);

            _lastPosition = position;

            MouseEventArgs args = CreateMouseEventArgs(position, button);

            if (pressed)
            {
                MouseButtonDown?.Invoke(this, args);
            }
            else
            {
                MouseButtonUp?.Invoke(this, args);
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes extended mouse button messages.
        /// </summary>
        private bool ProcessXButton(
            IntPtr lParam,
            UIntPtr wParam,
            bool pressed)
        {
            ushort buttonValue = unchecked(
                (ushort)((wParam.ToUInt64() >> 16) & 0xFFFF));

            MouseButton button = (VirtualKey)buttonValue switch
            {
                VirtualKey.LeftButton => MouseButton.X1,
                VirtualKey.RightButton => MouseButton.X2,
                _ => MouseButton.None
            };

            if (button == MouseButton.None)
            {
                return false;
            }

            Point position = GetClientPosition(lParam);

            _lastPosition = position;

            MouseEventArgs args = CreateMouseEventArgs(position, button);

            if (pressed)
            {
                MouseButtonDown?.Invoke(this, args);
            }
            else
            {
                MouseButtonUp?.Invoke(this, args);
            }

            return true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes mouse wheel messages.
        /// </summary>
        private void ProcessMouseWheel(
            IntPtr lParam,
            UIntPtr wParam,
            bool horizontal)
        {
            Point position = GetClientPosition(lParam);

            if (ScreenToClient(_handle, ref position) == 0)
            {
                position = _lastPosition;
            }
            else
            {
                _lastPosition = position;
            }

            short delta = unchecked(
                (short)((wParam.ToUInt64() >> 16) & 0xFFFF));

            MouseEventArgs args = new MouseEventArgs(
                position.X,
                position.Y,
                MouseButton.None,
                delta,
                GetModifiers());

            if (horizontal)
            {
                MouseHorizontalWheelScrolled?.Invoke(this, args);
            }
            else
            {
                MouseWheelScrolled?.Invoke(this, args);
            }
        }

        //--------------------------------------------------------------------------------------------------
        //  Position and Modifier Helpers
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Creates mouse event arguments for the specified position.
        /// </summary>
        private MouseEventArgs CreateMouseEventArgs(
            Point position,
            MouseButton button = MouseButton.None)
        {
            return new MouseEventArgs(
                position.X,
                position.Y,
                button,
                0f,
                GetModifiers());
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets a client coordinate position from a mouse message.
        /// </summary>
        private static Point GetClientPosition(IntPtr lParam)
        {
            long value = lParam.ToInt64();

            return new Point
            {
                X = unchecked((short)(value & 0xFFFF)),
                Y = unchecked((short)((value >> 16) & 0xFFFF))
            };
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the current mouse position relative to the attached window.
        /// </summary>
        private Point GetCurrentClientPosition()
        {
            if (GetCursorPos(out Point position) != 0)
            {
                if (ScreenToClient(_handle, ref position) != 0)
                {
                    return position;
                }
            }

            return _lastPosition;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the currently pressed keyboard modifiers.
        /// </summary>
        private static KeyModifiers GetModifiers()
        {
            KeyModifiers modifiers = KeyModifiers.None;

            if (IsKeyDown(VirtualKey.Shift))
            {
                modifiers |= KeyModifiers.Shift;
            }

            if (IsKeyDown(VirtualKey.Control))
            {
                modifiers |= KeyModifiers.Control;
            }

            if (IsKeyDown(VirtualKey.Alt))
            {
                modifiers |= KeyModifiers.Alt;
            }

            return modifiers;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the specified virtual key is currently pressed.
        /// </summary>
        private static bool IsKeyDown(VirtualKey virtualKey)
        {
            return (GetKeyState((int)virtualKey) & 0x8000) != 0;
        }

        //--------------------------------------------------------------------------------------------------
        //  Lifecycle Helpers
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Clears the current window attachment state.
        /// </summary>
        private void ClearAttachment()
        {
            _handle = IntPtr.Zero;
            _threadId = 0;
            _trackingMouse = false;
            _lastPosition = default;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Verifies that the current operation is running on the attachment thread.
        /// </summary>
        private void VerifyThread()
        {
            if (_threadId != GetCurrentThreadId())
            {
                throw new InvalidOperationException(
                    "The input source must be detached on the thread that attached it.");
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Throws an exception if this instance has been disposed.
        /// </summary>
        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }

        //--------------------------------------------------------------------------------------------------
        //  Disposal
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc />
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Detach();

            _disposed = true;
        }
    }
}
