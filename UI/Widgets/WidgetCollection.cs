namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Manages the child widgets belonging to a widget or canvas.
    /// </summary>
    public sealed class WidgetCollection : IReadOnlyList<IWidget>
    {
        private readonly List<IWidget> _widgets = [];

        private readonly IWidget? _owner;

        /// <summary>
        ///     Gets the number of widgets in the collection.
        /// </summary>
        public int Count => _widgets.Count;

        /// <summary>
        ///     Gets the widget at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the widget.</param>
        /// <returns>The widget at the specified index.</returns>
        public IWidget this[int index] => _widgets[index];

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Initializes a root-level widget collection.
        /// </summary>
        public WidgetCollection()
        {
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Initializes a child collection belonging to a widget.
        /// </summary>
        /// <param name="owner">The widget that owns this collection.</param>
        internal WidgetCollection(IWidget owner)
        {
            ArgumentNullException.ThrowIfNull(owner);

            _owner = owner;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Adds a widget to the collection.
        /// </summary>
        /// <param name="widget">The widget to add.</param>
        public void Add(IWidget widget)
        {
            ArgumentNullException.ThrowIfNull(widget);

            for (IWidget? current = _owner;
                 current is not null;
                 current = current.Parent)
            {
                if (ReferenceEquals(current, widget))
                {
                    throw new InvalidOperationException(
                        "A widget cannot contain itself or one of its ancestors.");
                }
            }

            _widgets.Add(widget);

            widget.Parent = _owner;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes a widget from the collection.
        /// </summary>
        /// <param name="widget">The widget to remove.</param>
        /// <returns>
        ///     <see langword="true"/> if the widget was removed; otherwise,
        ///     <see langword="false"/>.
        /// </returns>
        public bool Remove(IWidget widget)
        {
            ArgumentNullException.ThrowIfNull(widget);

            if (!_widgets.Remove(widget))
            {
                return false;
            }

            widget.Parent = null;

            return true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes the widget at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the widget.</param>
        public void RemoveAt(int index)
        {
            IWidget widget = _widgets[index];

            _widgets.RemoveAt(index);

            widget.Parent = null;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes all widgets from the collection.
        /// </summary>
        public void Clear()
        {
            foreach (IWidget widget in _widgets)
            {
                widget.Parent = null;
            }

            _widgets.Clear();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the collection contains the specified widget.
        /// </summary>
        /// <param name="widget">The widget to locate.</param>
        /// <returns>
        ///     <see langword="true"/> if the widget exists in the collection;
        ///     otherwise, <see langword="false"/>.
        /// </returns>
        public bool Contains(IWidget widget)
        {
            ArgumentNullException.ThrowIfNull(widget);

            return _widgets.Contains(widget);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the zero-based index of the specified widget.
        /// </summary>
        /// <param name="widget">The widget to locate.</param>
        /// <returns>The index of the widget, or -1 if it is not found.</returns>
        public int IndexOf(IWidget widget)
        {
            ArgumentNullException.ThrowIfNull(widget);

            return _widgets.IndexOf(widget);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns an enumerator for the collection.
        /// </summary>
        /// <returns>An enumerator over the widgets.</returns>
        public IEnumerator<IWidget> GetEnumerator()
        {
            return _widgets.GetEnumerator();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns a non-generic enumerator for the collection.
        /// </summary>
        /// <returns>A non-generic enumerator over the widgets.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
