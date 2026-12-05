
using Vortice.Mathematics;

using REDaemon.Core.Configuration;
using REDaemon.UI.Rendering;
using REDaemon.UI.Resources;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon.UI.Widgets
{
    /// <summary>
    ///     Represents an individual game entry in a game list.
    /// </summary>
    public sealed class GameListItemWidget : Widget
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly DiscoveredGame _game;
        private ImageSource? _boxArt;
        private bool _selected;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the discovered game represented by this widget.
        /// </summary>
        public DiscoveredGame Game => _game;

        /// <summary>
        ///     Gets or sets the box art displayed by this widget.
        /// </summary>
        public ImageSource? BoxArt
        {
            get => _boxArt;
            set => _boxArt = value;
        }

        /// <summary>
        ///     Gets or sets whether this game entry is selected.
        /// </summary>
        public bool Selected
        {
            get => _selected;
            set => _selected = value;
        }

        /// <summary>
        ///     Gets or sets the presentation mode.
        /// </summary>
        public GameListViewMode ViewMode { get; set; }

        /// <summary>
        ///     Gets or sets the font used to display the game name.
        /// </summary>
        public Font? NameFont { get; set; }

        /// <summary>
        ///     Gets or sets the font used to display game metadata.
        /// </summary>
        public Font? MetadataFont { get; set; }

        /// <summary>
        ///     Gets or sets the background color.
        /// </summary>
        public Color4 BackgroundColor { get; set; }

        /// <summary>
        ///     Gets or sets the selected background color.
        /// </summary>
        public Color4 SelectedColor { get; set; }

        /// <summary>
        ///     Gets or sets the foreground color.
        /// </summary>
        public Color4 ForegroundColor { get; set; }

        /// <summary>
        ///     Gets or sets the secondary text color.
        /// </summary>
        public Color4 SecondaryColor { get; set; }

        /// <inheritdoc />
        public bool CanFocus { get; set; } = true;

        /// <inheritdoc />
        public bool IsFocused { get; set; } = false;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new instance of the GameListItemWidget class.
        /// </summary>
        /// <param name="context">The drawing context.</param>
        /// <param name="game">The discovered game represented by this widget.</param>
        public GameListItemWidget(
            IDrawingContext context,
            DiscoveredGame game)
            : base(context)
        {
            ArgumentNullException.ThrowIfNull(game);

            _game = game;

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
        /// <inheritdoc/>
        public override void Draw()
        {
            if (!Visible || DrawingContext is null)
                return;

            if (ViewMode == GameListViewMode.Rows)
                DrawRow();
            else
                DrawGridItem();

            base.Draw();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the game entry in row presentation mode.
        /// </summary>
        private void DrawRow()
        {
            IDrawingContext context = DrawingContext!;

            Rect bounds = new(X, Y, Width, Height);

            context.FillRectangle(
                bounds,
                _selected ? SelectedColor : BackgroundColor);

            float padding = 8.0f;
            float artSize = Height - padding * 2.0f;

            Rect artBounds = new(
                X + padding,
                Y + padding,
                artSize,
                artSize);

            DrawBoxArt(artBounds);

            float textX = artBounds.Right + padding;

            Rect nameBounds = new(
                textX,
                Y + padding,
                Width - (textX - X) - padding,
                24.0f);

            if (NameFont is not null)
            {
                context.DrawText(
                    _game.Definition.Name,
                    nameBounds,
                    NameFont,
                    ForegroundColor,
                    HorizontalTextAlignment.Leading,
                    VerticalTextAlignment.Center);
            }

            if (MetadataFont is not null)
            {
                string metadata = _game.Definition.Release?.Year.ToString() ?? string.Empty;

                Rect metadataBounds = new(
                    textX,
                    nameBounds.Bottom,
                    nameBounds.Width,
                    20.0f);

                context.DrawText(
                    metadata,
                    metadataBounds,
                    MetadataFont,
                    SecondaryColor,
                    HorizontalTextAlignment.Leading,
                    VerticalTextAlignment.Center);
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the game entry in grid presentation mode.
        /// </summary>
        private void DrawGridItem()
        {
            IDrawingContext context = DrawingContext!;

            Rect bounds = new(X, Y, Width, Height);

            context.FillRectangle(
                bounds,
                _selected ? SelectedColor : BackgroundColor);

            float padding = 8.0f;

            float artWidth = Width - padding * 2.0f;
            float artHeight = artWidth * 1.4f;

            Rect artBounds = new(
                X + padding,
                Y + padding,
                artWidth,
                MathHelper.Min(artHeight, Height - 48.0f - padding * 2.0f));

            DrawBoxArt(artBounds);

            if (NameFont is not null)
            {
                Rect nameBounds = new(
                    X + padding,
                    artBounds.Bottom + padding,
                    Width - padding * 2.0f,
                    Height - (artBounds.Bottom - Y) - padding);

                context.DrawText(
                    _game.Definition.Name,
                    nameBounds,
                    NameFont,
                    ForegroundColor,
                    HorizontalTextAlignment.Leading,
                    VerticalTextAlignment.Center);
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Draws the box art when an available device bitmap exists.
        /// </summary>
        /// <param name="bounds">The destination rectangle.</param>
        private void DrawBoxArt(Rect bounds)
        {
            if (_boxArt?.Bitmap is not null)
            {
                DrawingContext!.DrawImage(_boxArt, bounds);
                return;
            }

            DrawingContext!.FillRectangle(
                bounds,
                BackgroundColor);
        }
    }
}
