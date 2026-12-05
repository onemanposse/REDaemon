using Vortice.Mathematics;

using REDaemon.Core.Configuration;
using REDaemon.UI.Input;
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;
using MathHelper = REDaemon.Core.Math.MathHelper;


namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Displays a collection of discovered games in row or grid presentation mode.
    /// </summary>
    public sealed class GameListWidget : StyledWidget
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly List<GameListItemWidget> _items = [];

        private GameListItemWidget? _selectedItem;

        private GameListViewMode _viewMode = GameListViewMode.Rows;

        private int _zoomLevel = 100;

        private float _scrollOffset;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the discovered games displayed by this widget.
        /// </summary>
        public IReadOnlyList<GameListItemWidget> Items => _items;

        /// <summary>
        ///     Gets the currently selected game.
        /// </summary>
        public DiscoveredGame? SelectedGame => _selectedItem?.Game;

        /// <summary>
        ///     Gets or sets the presentation mode.
        /// </summary>
        public GameListViewMode ViewMode
        {
            get => _viewMode;
            set
            {
                if (_viewMode == value)
                    return;

                _viewMode = value;

                UpdateLayout();
            }
        }

        /// <summary>
        ///     Gets the current grid zoom percentage.
        /// </summary>
        public int ZoomLevel => _zoomLevel;

        /// <summary>
        ///     Gets or sets the minimum grid zoom percentage.
        /// </summary>
        public int MinimumZoom
        {
            get; set;
        } = 50;

        /// <summary>
        ///     Gets or sets the maximum grid zoom percentage.
        /// </summary>
        public int MaximumZoom
        {
            get; set;
        } = 200;

        /// <summary>
        ///     Gets or sets the grid zoom increment.
        /// </summary>
        public int ZoomStep
        {
            get; set;
        } = 10;

        /// <summary>
        ///     Gets or sets the default row height.
        /// </summary>
        public float RowHeight
        {
            get; set;
        } = 72.0f;

        /// <summary>
        ///     Gets or sets the default grid item width.
        /// </summary>
        public float GridItemWidth
        {
            get; set;
        } = 180.0f;

        /// <summary>
        ///     Gets or sets the default grid item height.
        /// </summary>
        public float GridItemHeight
        {
            get; set;
        } = 270.0f;

        /// <summary>
        ///     Gets or sets the spacing between game entries.
        /// </summary>
        public float ItemSpacing
        {
            get; set;
        } = 8.0f;

        /// <summary>
        ///     Gets or sets the function used to retrieve game box art.
        /// </summary>
        public Func<DiscoveredGame, ImageSource?>? BoxArtProvider
        {
            get; set;
        }

        //--------------------------------------------------------------------------------------------------
        //  Overrides
        //--------------------------------------------------------------------------------------------------

        /// <inheritdoc/>
        public override float Width
        {
            get => base.Width;
            set
            {
                if (MathHelper.Abs(base.Width - value) < MathHelper.Epsilon)
                    return;

                base.Width = value;
                UpdateLayout();
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override float Height
        {
            get => base.Height;
            set
            {
                if (MathHelper.Abs(base.Height - value) < MathHelper.Epsilon)
                    return;

                base.Height = value;
                UpdateLayout();
            }
        }


        //==================================================================================================
        //  Events
        //==================================================================================================

        /// <summary>
        ///     Occurs when the selected game changes.
        /// </summary>
        public event EventHandler? SelectionChanged;

        /// <summary>
        ///     Occurs when the grid zoom level changes.
        /// </summary>
        public event EventHandler? ZoomChanged;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the GameListWidget class.
        /// </summary>
        /// <param name="context">The drawing context.</param>
        public GameListWidget(IDrawingContext context)
            : base(context)
        {
            ArgumentNullException.ThrowIfNull(context);

            Visible = true;
            Enabled = true;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <inheritdoc />
        public void OnFocusGained() { }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc />
        public void OnFocusLost() { }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Adds a discovered game to the list.
        /// </summary>
        /// <param name="game">The discovered game to add.</param>
        public void AddGame(DiscoveredGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            IDrawingContext context = DrawingContext!;

            GameListItemWidget item = new(context, game)
            {
                ViewMode = _viewMode,
                BoxArt = BoxArtProvider?.Invoke(game)
            };

            _items.Add(item);

            Children.Add(item);

            UpdateLayout();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes all games from the list.
        /// </summary>
        public void Clear()
        {
            Children.Clear();

            _items.Clear();

            _selectedItem = null;
            _scrollOffset = 0.0f;

            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Selects the specified game entry.
        /// </summary>
        /// <param name="item">The game entry to select, or null to clear selection.</param>
        public void Select(GameListItemWidget? item)
        {
            if (item is not null && !_items.Contains(item))
            {
                throw new ArgumentException(
                    "The specified item does not belong to this game list.",
                    nameof(item));
            }

            if (ReferenceEquals(_selectedItem, item))
                return;

            if (_selectedItem is not null)
                _selectedItem.Selected = false;

            _selectedItem = item;

            if (_selectedItem is not null)
                _selectedItem.Selected = true;

            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Changes the grid zoom level.
        /// </summary>
        /// <param name="delta">The number of zoom increments to apply.</param>
        public void ChangeZoom(int delta)
        {
            if (_viewMode != GameListViewMode.Grid || delta == 0)
                return;

            int newZoom = _zoomLevel + delta * ZoomStep;

            newZoom = MathHelper.Max(MinimumZoom, MathHelper.Min(MaximumZoom, newZoom));

            if (newZoom == _zoomLevel)
                return;

            _zoomLevel = newZoom;

            UpdateLayout();

            ZoomChanged?.Invoke(this, EventArgs.Empty);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Handles pointer wheel input.
        /// </summary>
        /// <param name="args">The pointer event data.</param>
        public void HandlePointerWheel(Input.MouseEventArgs args)
        {
            ArgumentNullException.ThrowIfNull(args);

            if (_viewMode == GameListViewMode.Grid &&
                (args.Modifiers & KeyModifiers.Control) != 0)
            {
                if (args.WheelDelta != 0.0f)
                {
                    ChangeZoom(args.WheelDelta > 0.0f ? 1 : -1);
                }

                return;
            }

            _scrollOffset -= args.WheelDelta / 120.0f * 40.0f;

            UpdateScrollOffset();

            UpdateLayout();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Updates the positions and dimensions of all game entries.
        /// </summary>
        private void UpdateLayout()
        {
            if (_viewMode == GameListViewMode.Rows)
            {
                UpdateRowLayout();
            }
            else
            {
                UpdateGridLayout();
            }

            UpdateScrollOffset();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Arranges game entries in a vertical sequence of rows.
        /// </summary>
        private void UpdateRowLayout()
        {
            float itemHeight = RowHeight;
            float itemWidth = MathHelper.Max(0.0f, Width - ItemSpacing * 2.0f);

            float y = Y + ItemSpacing - _scrollOffset;

            foreach (GameListItemWidget item in _items)
            {
                item.ViewMode = GameListViewMode.Rows;

                item.X = X + ItemSpacing;
                item.Y = y;
                item.Width = itemWidth;
                item.Height = itemHeight;

                y += itemHeight + ItemSpacing;
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Arranges game entries in a multi-column grid.
        /// </summary>
        private void UpdateGridLayout()
        {
            float zoom = _zoomLevel / 100.0f;

            float itemWidth = GridItemWidth * zoom;
            float itemHeight = GridItemHeight * zoom;

            float availableWidth = MathHelper.Max(0.0f, Width - ItemSpacing * 2.0f);

            int columns = MathHelper.Max(1,
                (int)((availableWidth + ItemSpacing) / (itemWidth + ItemSpacing)));

            float startX = X + ItemSpacing;

            for (int i = 0; i < _items.Count; i++)
            {
                GameListItemWidget item = _items[i];

                int column = i % columns;
                int row = i / columns;

                item.ViewMode = GameListViewMode.Grid;

                item.Width = itemWidth;
                item.Height = itemHeight;

                item.X = startX + column * (itemWidth + ItemSpacing);
                item.Y = Y + ItemSpacing +
                    row * (itemHeight + ItemSpacing) - _scrollOffset;
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Keeps the scroll offset within the content boundaries.
        /// </summary>
        private void UpdateScrollOffset()
        {
            float contentHeight;

            if (_viewMode == GameListViewMode.Rows)
            {
                contentHeight = _items.Count * (RowHeight + ItemSpacing);
            }
            else
            {
                float zoom = _zoomLevel / 100.0f;

                float itemHeight = GridItemHeight * zoom;

                float itemWidth = GridItemWidth * zoom;

                float availableWidth = MathHelper.Max(
                    0.0f,
                    Width - ItemSpacing * 2.0f);

                int columns = MathHelper.Max(1,
                    (int)((availableWidth + ItemSpacing) / (itemWidth + ItemSpacing)));

                int rows = (_items.Count + columns - 1) / columns;

                contentHeight = rows * (itemHeight + ItemSpacing);
            }

            float maximumOffset = MathHelper.Max(
                0.0f,
                contentHeight - Height);

            _scrollOffset = MathHelper.Max(
                0.0f,
                MathHelper.Min(maximumOffset, _scrollOffset));
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible || DrawingContext is null)
                return;

            DrawingContext.FillRectangle(
                new Rect(X, Y, Width, Height),
                BackgroundColor);

            DrawingContext.PushClip(new Rect(X, Y, Width, Height));

            try
            {
                foreach (GameListItemWidget item in _items)
                {
                    if (item.Visible)
                        item.Draw();
                }
            }
            finally
            {
                DrawingContext.PopClip();
            }

            base.Draw();
        }

        //--------------------------------------------------------------------------------------------------
        /// <inheritdoc/>
        public override void Update(TimeSpan elapsed)
        {
            if (!Visible)
                return;

            foreach (GameListItemWidget item in _items)
            {
                if (item.Visible && item.Enabled)
                    item.Update(elapsed);
            }
        }
    }
}
