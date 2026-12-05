using Vortice.Mathematics;

using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;
using REDaemon.UI.Widgets;
using REDaemon.UI.Input;

namespace REDaemon.UI
{
    /// <summary>
    ///     Provides the abstract base class for all user interface widgets.
    /// </summary>
    public abstract class Widget : IWidget, IFocusable
    {
        //==================================================================================================
        //  Events
        //==================================================================================================

        /// <inheritdoc />
        public event EventHandler? FocusRequested;


        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly IDrawingContext? _drawingContext;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the drawing context associated with this widget.
        /// </summary>
        protected IDrawingContext? DrawingContext => _drawingContext;

        /// <summary>
        ///     Gets the active style inherited from the owning canvas.
        /// </summary>
        protected Style? ActiveStyle
        {
            get
            {
                for (IWidget? current = this; current is not null; current = current.Parent)
                {
                    if (current is Canvas canvas)
                        return canvas.Style;
                }

                return null;
            }
        }

        /// <inheritdoc/>
        public virtual IWidget? Parent { get; set; }

        /// <inheritdoc/>
        public WidgetCollection Children { get; }

        /// <inheritdoc/>
        public virtual float X { get; set; }

        /// <inheritdoc/>
        public virtual float Y { get; set; }

        /// <inheritdoc/>
        public virtual float Width { get; set; }

        /// <inheritdoc/>
        public virtual float Height { get; set; }

        /// <summary>
        ///     Gets the rectangular bounds of the widget.
        /// </summary>
        public Rect Bounds => new Rect(X, Y, Width, Height);

        /// <inheritdoc/>
        public bool Visible { get; set; }

        /// <inheritdoc/>
        public bool Enabled{ get; set; }

        public bool CanFocus { get; set; }

        public bool IsFocused { get; set; }


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the Widget class with the specified drawing context.
        /// </summary>
        /// <param name="context">
        ///     The drawing context used by the widget, or null if no context is specified.
        /// </param>
        public Widget(IDrawingContext? context)
            : this()
        {
            _drawingContext = context;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Initializes a new widget.
        /// </summary>
        protected Widget()
        {
            Children = new WidgetCollection(this);

            Visible = true;
            Enabled = true;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <inheritdoc />
        public virtual void Draw()
        {
            if (!Visible)
                return;

            foreach (IWidget child in Children)
            {
                if (child.Visible)
                    child.Draw();
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void Update(TimeSpan elapsed)
        {

        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Requests keyboard focus for this widget.
        /// </summary>
        protected void RequestFocus()
        {
            FocusRequested?.Invoke(this, EventArgs.Empty);
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnFocusGained()
        {
            IsFocused = true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public virtual void OnFocusLost()
        {
            IsFocused = false;
        }
    }
}
