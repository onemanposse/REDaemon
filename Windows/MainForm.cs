using System.Windows.Forms;
using Vortice.Mathematics;

using REDaemon.UI.Rendering;
using REDaemon.UI;
using ApplicationContext = REDaemon.Runtime.ApplicationContext;

namespace REDaemon
{
    public partial class MainForm : Form
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly ApplicationContext _context;
        private readonly Direct2DRenderer _renderer;
        private readonly Canvas _canvas;
        private bool _widgetsInitialized = false;

        //==================================================================================================
        //  Properties
        //==================================================================================================

        public SizeI Size => new SizeI(ClientSize.Width, ClientSize.Height);


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the MainForm class.
        /// </summary>
        /// <param name="context">The application context for the form.</param>
        public MainForm(ApplicationContext context)
        {
            _context  = context;
            _renderer = new Direct2DRenderer();
            _canvas   = new Canvas(_renderer.Context);

            InitializeComponent();
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Raises the <see cref="E:System.Windows.Forms.Control.HandleCreated"/> event and attaches
        ///     the canvas to the control.
        /// </summary>
        /// <param name="e">An <see cref="T:System.EventArgs"/> that contains the event data.</param>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            _canvas.Attach(Handle, Size);

            if (!_widgetsInitialized)
            {
                InitializeWidgets();
                _widgetsInitialized = true;
            }
            else
            {
                LayoutWidgets();
            }

            Invalidate();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Renders the client area using Direct2D.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            _canvas.Draw();
            
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Suppresses WinForms background painting.
        /// </summary>
        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Raises the Resize event and resizes the attached canvas to the client's dimensions.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_canvas is null || !_canvas.IsAttached)
                return;

            _canvas.Resize(new SizeI(ClientSize.Width, ClientSize.Height));

            LayoutWidgets();

            Invalidate();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Raises the <see cref="EventArgs"/> for the shown event.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Program.WriteColor("MainForm: SHOWN", ConsoleColor.Green);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Handles destruction of the control handle and detaches the canvas.
        /// </summary>
        /// <param name="e">The event data.</param>
        protected override void OnHandleDestroyed(EventArgs e)
        {
            _canvas.Detach();

            base.OnHandleDestroyed(e);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }

                DisposeWidgets();

                _canvas?.Dispose();
                _renderer?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
