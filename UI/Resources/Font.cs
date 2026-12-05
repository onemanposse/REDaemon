using Vortice.DirectWrite;
using DWrite = Vortice.DirectWrite;

namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Describes the font properties used to render text.
    /// </summary>
    public sealed class Font : IDisposable
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private readonly IDWriteFactory _factory;
        private IDWriteTextFormat? _textFormat;
        private bool _isDisposed;


        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the font family name.
        /// </summary>
        public string Family
        {
            get;
        }

        /// <summary>
        ///     Gets the font size in device-independent pixels.
        /// </summary>
        public float Size
        {
            get;
        }

        /// <summary>
        ///     Gets the font weight.
        /// </summary>
        public FontWeight Weight
        {
            get;
        }

        /// <summary>
        ///     Gets the font style.
        /// </summary>
        public FontStyle Style
        {
            get;
        }

        /// <summary>
        ///     Gets the font stretch.
        /// </summary>
        public FontStretch Stretch
        {
            get;
        }

        /// <summary>
        ///     Gets the DirectWrite text format.
        /// </summary>
        public IDWriteTextFormat? TextFormat => _textFormat;


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new font description.
        /// </summary>
        /// <param name="family">The font family name.</param>
        /// <param name="size">The font size in device-independent pixels.</param>
        /// <param name="weight">The font weight.</param>
        /// <param name="style">The font style.</param>
        /// <param name="stretch">The font stretch.</param>
        public Font(
            IDWriteFactory factory,
            string family,
            float size,
            FontWeight weight   = FontWeight.Normal,
            FontStyle style     = FontStyle.Normal,
            FontStretch stretch = FontStretch.Normal)
        {
            ArgumentNullException.ThrowIfNull(factory);
            ArgumentException.ThrowIfNullOrWhiteSpace(family);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

            _factory = factory;

            Family  = family;
            Size    = size;
            Weight  = weight;
            Style   = style;
            Stretch = stretch;

            _textFormat = _factory.CreateTextFormat(
                Family,
                null,
                (DWrite.FontWeight)Weight,
                (DWrite.FontStyle)Style,
                (DWrite.FontStretch)Stretch,
                Size);
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Creates a text layout using the specified dimensions and alignment.
        /// </summary>
        /// <param name="text">The text to lay out.</param>
        /// <param name="width">The maximum layout width.</param>
        /// <param name="height">The maximum layout height.</param>
        /// <param name="horizontalAlignment">The horizontal text alignment.</param>
        /// <param name="verticalAlignment">The vertical paragraph alignment.</param>
        /// <returns>A disposable text layout.</returns>
        internal IDWriteTextLayout CreateTextLayout(
            string text,
            float width,
            float height,
            HorizontalTextAlignment horizontalAlignment,
            VerticalTextAlignment verticalAlignment)
        {
            ArgumentNullException.ThrowIfNull(text);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

            ObjectDisposedException.ThrowIf(_isDisposed, this);

            IDWriteTextLayout layout = _factory.CreateTextLayout(
                text,
                _textFormat!,
                width,
                height);

            var alignments = ConvertAlignment(horizontalAlignment, verticalAlignment);

            try
            {
                layout.TextAlignment      = alignments.Horizontal;
                layout.ParagraphAlignment = alignments.Vertical;

                return layout;
            }
            catch
            {
                layout.Dispose();
                throw;
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Measures the specified text without width or height constraints.
        /// </summary>
        /// <param name="text">The text to measure.</param>
        /// <returns>The dimensions required to render the text.</returns>
        public SizeF MeasureText(string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            using IDWriteTextLayout layout = _factory.CreateTextLayout(
                text,
                _textFormat!,
                float.MaxValue,
                float.MaxValue);

            var metrics = layout.Metrics;

            return new SizeF(metrics.Width, metrics.Height);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Measures the specified text within the supplied constraints.
        /// </summary>
        /// <param name="text">The text to measure.</param>
        /// <param name="constraints">The maximum layout dimensions.</param>
        /// <returns>The dimensions required to render the text.</returns>
        public SizeF MeasureText(string text, SizeF constraints)
        {
            ArgumentNullException.ThrowIfNull(text);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(constraints.Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(constraints.Height);

            using IDWriteTextLayout layout = _factory.CreateTextLayout(
                text,
                _textFormat!,
                constraints.Width,
                constraints.Height);

            var metrics = layout.Metrics;

            return new SizeF(metrics.Width, metrics.Height);
        }

        //--------------------------------------------------------------------------------------------------
        //  IDisposable
        //--------------------------------------------------------------------------------------------------

        /// <summary>
        ///     Releases all resources owned by the font.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _textFormat?.Dispose();
            _textFormat = null;

            _isDisposed = true;
        }


        //==================================================================================================
        //  Static Methods
        //==================================================================================================
        /// <summary>
        ///     Converts horizontal and vertical text alignment values to text and paragraph alignment values.
        /// </summary>
        /// <param name="horizontalAlignment">The horizontal text alignment to convert.</param>
        /// <param name="verticalAlignment">The vertical text alignment to convert.</param>
        /// <returns>A tuple containing the converted text alignment and paragraph alignment.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An alignment value is not a supported horizontal or vertical text alignment.</exception>
        public static (TextAlignment Horizontal, ParagraphAlignment Vertical) ConvertAlignment(
            HorizontalTextAlignment horizontalAlignment,
            VerticalTextAlignment verticalAlignment)
        {
            TextAlignment textAlignment = horizontalAlignment switch
            {
                HorizontalTextAlignment.Leading   => TextAlignment.Leading,
                HorizontalTextAlignment.Center    => TextAlignment.Center,
                HorizontalTextAlignment.Trailing  => TextAlignment.Trailing,
                HorizontalTextAlignment.Justified => TextAlignment.Justified,
                _ => throw new ArgumentOutOfRangeException(nameof(horizontalAlignment))
            };
            ParagraphAlignment paragraphAlignment = verticalAlignment switch
            {
                VerticalTextAlignment.Top    => ParagraphAlignment.Near,
                VerticalTextAlignment.Center => ParagraphAlignment.Center,
                VerticalTextAlignment.Bottom => ParagraphAlignment.Far,
                _ => throw new ArgumentOutOfRangeException(nameof(verticalAlignment))
            };
            return (textAlignment, paragraphAlignment);
        }
    }
}
