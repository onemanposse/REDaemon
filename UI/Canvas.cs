using Vortice.Mathematics;

using REDaemon.UI.Input;
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;
using REDaemon.UI.Widgets;

namespace REDaemon.UI
{
    /// <summary>
    ///     Represents the drawable client area of a native window and provides the foundation for the
    ///     REDaemon user interface.
    /// </summary>
    public sealed class Canvas : Widget, IInputSource, IDisposable
    {
        //==================================================================================================
        //  Events
        //==================================================================================================

        /// <summary>
        ///     Occurs when the mouse pointer enters the canvas.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseEntered;

        /// <summary>
        ///     Occurs when the mouse pointer leaves the canvas.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseLeft;

        /// <summary>
        ///     Occurs when the mouse pointer moves over the canvas.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseMoved;

        /// <summary>
        ///     Occurs when a mouse button is pressed over the canvas.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseButtonDown;

        /// <summary>
        ///     Occurs when a mouse button is released over the canvas.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseButtonUp;

        /// <summary>
        ///     Occurs when the vertical mouse wheel is scrolled.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseWheelScrolled;

        /// <summary>
        ///     Occurs when the horizontal mouse wheel is scrolled.
        /// </summary>
        public event EventHandler<MouseEventArgs>? MouseHorizontalWheelScrolled;

        /// <summary>
        ///     Occurs when a keyboard key is pressed.
        /// </summary>
        public event EventHandler<KeyboardEventArgs>? KeyDown;

        /// <summary>
        ///     Occurs when a keyboard key is released.
        /// </summary>
        public event EventHandler<KeyboardEventArgs>? KeyUp;


        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly IRenderContext _renderContext;

        private IntPtr _handle;
        private Win32InputSource? _inputSource;

        private IWidget? _hoveredWidget;
        private IWidget? _mouseCapture;
        private IWidget? _focusedWidget;

        private MouseButton _capturedButton;

        private bool _disposed;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the rendering context associated with this instance.
        /// </summary>
        public IRenderContext RenderContext => _renderContext;

        /// <summary>
        ///     Gets the active Win32 input source.
        /// </summary>
        public Win32InputSource? InputSource => _inputSource;

        /// <summary>
        ///     Gets the native window handle associated with this canvas.
        /// </summary>
        public IntPtr Handle => _handle;

        /// <summary>
        ///     Gets the dimensions of the client area.
        /// </summary>
        public SizeI Size => _renderContext.Size;

        /// <summary>
        ///     Gets whether the canvas is currently attached to a native window.
        /// </summary>
        public bool IsAttached => _handle != IntPtr.Zero;

        /// <summary>
        ///     Gets or sets the active visual style.
        /// </summary>
        public Style Style { get; set; } = new Style();


        //==================================================================================================
        //  Overrides
        //==================================================================================================

        /// <summary>
        ///     Gets the parent of the canvas.
        /// </summary>
        public override IWidget? Parent => null;

        /// <summary>
        ///     Gets the horizontal position of the canvas.
        /// </summary>
        public override float X => 0.0f;

        /// <summary>
        ///     Gets the vertical position of the canvas.
        /// </summary>
        public override float Y => 0.0f;

        /// <summary>
        ///     Gets the width of the canvas.
        /// </summary>
        public override float Width => _renderContext.Size.Width;

        /// <summary>
        ///     Gets the height of the canvas.
        /// </summary>
        public override float Height => _renderContext.Size.Height;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the <see cref="Canvas"/> class.
        /// </summary>
        /// <param name="renderContext">The rendering context used by the canvas.</param>
        public Canvas(IRenderContext renderContext)
            : base(renderContext)
        {
            ArgumentNullException.ThrowIfNull(renderContext);

            _renderContext = renderContext;
            _inputSource = new Win32InputSource();
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================
        //  Render Context
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Attaches the canvas to a native window handle.
        /// </summary>
        /// <param name="handle">The native window handle.</param>
        /// <param name="size">The initial client-area dimensions.</param>
        public void Attach(IntPtr handle, SizeI size)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (handle == IntPtr.Zero)
            {
                throw new ArgumentException(
                    "A valid window handle is required.",
                    nameof(handle));
            }

            Detach();

            _renderContext.Attach(handle, size);
            _inputSource?.Attach(handle);

            _handle = handle;

            SubscribeToInputEvents();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Updates the canvas dimensions and resizes its rendering surface.
        /// </summary>
        /// <param name="size">The new client-area dimensions.</param>
        public void Resize(SizeI size)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (IsAttached)
                _renderContext.Resize(size);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Detaches the canvas from its associated native window.
        /// </summary>
        public void Detach()
        {
            if (_disposed)
                return;

            if (_hoveredWidget is IMouseInput hovered)
                hovered.OnMouseLeave(new MouseEventArgs(0, 0));

            if (_mouseCapture is IMouseInput captured)
            {
                captured.OnMouseReleased(
                    new MouseEventArgs(0, 0, _capturedButton));
            }

            SetFocus(null);

            _hoveredWidget = null;
            _mouseCapture = null;
            _capturedButton = MouseButton.None;

            UnsubscribeFromInputEvents();

            _inputSource?.Detach();
            _renderContext.Detach();

            _handle = IntPtr.Zero;
        }

        //--------------------------------------------------------------------------------------------------
        //  Input Event Subscription
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Subscribes the canvas input handlers to the configured input source.
        /// </summary>
        private void SubscribeToInputEvents()
        {
            if (_inputSource is not null)
            {
                _inputSource.MouseEntered += OnMouseEntered;
                _inputSource.MouseLeft += OnMouseLeft;
                _inputSource.MouseMoved += OnMouseMoved;
                _inputSource.MouseButtonDown += OnMouseButtonDown;
                _inputSource.MouseButtonUp += OnMouseButtonUp;
                _inputSource.MouseWheelScrolled += OnMouseWheelScrolled;
                _inputSource.MouseHorizontalWheelScrolled += OnMouseHorizontalWheelScrolled;
                _inputSource.KeyDown += OnKeyDown;
                _inputSource.KeyUp += OnKeyUp;
            }

            SubscribeToFocusRequests(this);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Unsubscribes the canvas input handlers from the configured input source.
        /// </summary>
        private void UnsubscribeFromInputEvents()
        {
            if (_inputSource is not null)
            {
                _inputSource.MouseEntered -= OnMouseEntered;
                _inputSource.MouseLeft -= OnMouseLeft;
                _inputSource.MouseMoved -= OnMouseMoved;
                _inputSource.MouseButtonDown -= OnMouseButtonDown;
                _inputSource.MouseButtonUp -= OnMouseButtonUp;
                _inputSource.MouseWheelScrolled -= OnMouseWheelScrolled;
                _inputSource.MouseHorizontalWheelScrolled -= OnMouseHorizontalWheelScrolled;
                _inputSource.KeyDown -= OnKeyDown;
                _inputSource.KeyUp -= OnKeyUp;
            }

            UnsubscribeFromFocusRequests(this);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Subscribes to focus requests from a widget and all its descendants.
        /// </summary>
        /// <param name="widget">The widget whose subtree is being subscribed.</param>
        private void SubscribeToFocusRequests(Widget widget)
        {
            widget.FocusRequested += OnFocusRequested;

            foreach (IWidget child in widget.Children)
            {
                if (child is Widget childWidget)
                    SubscribeToFocusRequests(childWidget);
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Unsubscribes from focus requests from a widget and all its descendants.
        /// </summary>
        /// <param name="widget">The widget whose subtree is being unsubscribed.</param>
        private void UnsubscribeFromFocusRequests(Widget widget)
        {
            widget.FocusRequested -= OnFocusRequested;

            foreach (IWidget child in widget.Children)
            {
                if (child is Widget childWidget)
                    UnsubscribeFromFocusRequests(childWidget);
            }
        }


        //==================================================================================================
        //  Implementation
        //==================================================================================================

        /// <summary>
        ///     Renders a frame to the attached native window.
        /// </summary>
        public override void Draw()
        {
            if (!Visible || !IsAttached)
                return;

            ObjectDisposedException.ThrowIf(_disposed, this);

            if (!_renderContext.BeginFrame())
                return;

            try
            {
                _renderContext.Clear(Style.Background);

                foreach (IWidget child in Children)
                {
                    if (child.Visible)
                        child.Draw();
                }
            }
            finally
            {
                _renderContext.EndFrame();
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override void Update(TimeSpan elapsed)
        {
            if (!Enabled)
                return;

            foreach (IWidget child in Children)
            {
                if (child.Enabled)
                    child.Update(elapsed);
            }
        }

        //--------------------------------------------------------------------------------------------------
        //  Disposal
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Releases all resources owned by the canvas.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            Detach();

            _disposed = true;
        }


        //==================================================================================================
        //  Input Dispatch
        //==================================================================================================

        /// <summary>
        ///     Finds the topmost enabled and visible widget at the specified canvas coordinates.
        /// </summary>
        /// <param name="x">The horizontal canvas coordinate.</param>
        /// <param name="y">The vertical canvas coordinate.</param>
        /// <returns>The widget beneath the pointer, or null if no widget is found.</returns>
        private IWidget? HitTest(float x, float y)
        {
            for (int i = Children.Count - 1; i >= 0; i--)
            {
                IWidget? result = HitTestWidget(Children[i], x, y);

                if (result is not null)
                    return result;
            }

            return null;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Recursively searches a widget and its children for the topmost hit.
        /// </summary>
        /// <param name="widget">The widget being tested.</param>
        /// <param name="x">The horizontal canvas coordinate.</param>
        /// <param name="y">The vertical canvas coordinate.</param>
        /// <returns>The matching widget, or null.</returns>
        private IWidget? HitTestWidget(IWidget widget, float x, float y)
        {
            if (widget is not Widget target || !target.Visible || !target.Enabled)
                return null;

            Rect bounds = target.Bounds;

            if (x < bounds.X || y < bounds.Y ||
                x >= bounds.X + bounds.Width ||
                y >= bounds.Y + bounds.Height)
            {
                return null;
            }

            for (int i = target.Children.Count - 1; i >= 0; i--)
            {
                IWidget? result = HitTestWidget(target.Children[i], x, y);

                if (result is not null)
                    return result;
            }

            return widget is IMouseInput ? widget : null;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Updates the widget currently beneath the mouse pointer.
        /// </summary>
        /// <param name="widget">The widget beneath the pointer.</param>
        /// <param name="args">The mouse event data.</param>
        private void UpdateHoveredWidget(IWidget? widget, MouseEventArgs args)
        {
            if (ReferenceEquals(_hoveredWidget, widget))
                return;

            if (_hoveredWidget is IMouseInput previous)
                previous.OnMouseLeave(args);

            _hoveredWidget = widget;

            if (_hoveredWidget is IMouseInput current)
                current.OnMouseEnter(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Changes the widget receiving keyboard focus.
        /// </summary>
        /// <param name="widget">The widget to receive focus.</param>
        public void SetFocus(IWidget? widget)
        {
            IFocusable? focusable = widget as IFocusable;

            if (focusable is null || !focusable.CanFocus)
                widget = null;

            if (ReferenceEquals(_focusedWidget, widget))
                return;

            if (_focusedWidget is IFocusable previous)
                previous.OnFocusLost();

            _focusedWidget = widget;

            if (_focusedWidget is IFocusable current)
                current.OnFocusGained();
        }


        //==================================================================================================
        //  Input Event Handlers
        //==================================================================================================

        /// <summary>
        ///     Processes mouse pointer entry into the canvas.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseEntered(object? sender, MouseEventArgs args)
        {
            MouseEntered?.Invoke(this, args);

            UpdateHoveredWidget(HitTest(args.X, args.Y), args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes mouse pointer exit from the canvas.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseLeft(object? sender, MouseEventArgs args)
        {
            MouseLeft?.Invoke(this, args);

            UpdateHoveredWidget(null, args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes mouse pointer movement over the canvas.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseMoved(object? sender, MouseEventArgs args)
        {
            MouseMoved?.Invoke(this, args);

            IWidget? target = HitTest(args.X, args.Y);

            UpdateHoveredWidget(target, args);

            if (target is IMouseInput mouseInput)
                mouseInput.OnMouseMove(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes a mouse button press.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseButtonDown(object? sender, MouseEventArgs args)
        {
            MouseButtonDown?.Invoke(this, args);

            IWidget? target = HitTest(args.X, args.Y);

            UpdateHoveredWidget(target, args);

            if (args.Button == MouseButton.Left)
                SetFocus(target);

            _mouseCapture = target;
            _capturedButton = args.Button;

            if (_mouseCapture is IMouseInput mouseInput)
                mouseInput.OnMousePressed(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes a mouse button release.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseButtonUp(object? sender, MouseEventArgs args)
        {
            MouseButtonUp?.Invoke(this, args);

            IWidget? target = HitTest(args.X, args.Y);
            IWidget? captured = _mouseCapture;

            if (args.Button != _capturedButton)
                return;

            _mouseCapture = null;
            _capturedButton = MouseButton.None;

            if (captured is IMouseInput mouseInput)
                mouseInput.OnMouseReleased(args);

            if (args.Button == MouseButton.Left &&
                captured is IMouseInput clickTarget &&
                ReferenceEquals(captured, target))
            {
                clickTarget.OnClick(args);
            }

            UpdateHoveredWidget(target, args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes vertical mouse wheel input.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseWheelScrolled(object? sender, MouseEventArgs args)
        {
            MouseWheelScrolled?.Invoke(this, args);

            if (HitTest(args.X, args.Y) is IMouseInput mouseInput)
                mouseInput.OnMouseWheel(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Processes horizontal mouse wheel input.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The mouse event data.</param>
        private void OnMouseHorizontalWheelScrolled(object? sender, MouseEventArgs args)
        {
            MouseHorizontalWheelScrolled?.Invoke(this, args);

            if (HitTest(args.X, args.Y) is IMouseInput mouseInput)
                mouseInput.OnMouseWheel(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Routes keyboard input to the focused widget.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The keyboard event data.</param>
        private void OnKeyDown(object? sender, KeyboardEventArgs args)
        {
            KeyDown?.Invoke(this, args);

            if (_focusedWidget is IKeyboardInput keyboardInput)
                keyboardInput.OnKeyDown(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Routes keyboard release input to the focused widget.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="args">The keyboard event data.</param>
        private void OnKeyUp(object? sender, KeyboardEventArgs args)
        {
            KeyUp?.Invoke(this, args);

            if (_focusedWidget is IKeyboardInput keyboardInput)
                keyboardInput.OnKeyUp(args);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Handles a widget requesting keyboard focus.
        /// </summary>
        /// <param name="sender">The widget requesting focus.</param>
        /// <param name="args">The event arguments.</param>
        private void OnFocusRequested(object? sender, EventArgs args)
        {
            if (sender is IWidget widget)
                SetFocus(widget);
        }
    }
}
