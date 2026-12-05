namespace REDaemon.UI.Resources
{
    /// <summary>
    ///     Provides a keyed collection of reusable image resources.
    /// </summary>
    /// <typeparam name="TKey">The image key type.</typeparam>
    public sealed class ImageList<TKey> : IReadOnlyDictionary<TKey, ImageSource>
        where TKey : notnull
    {
        private readonly Dictionary<TKey, ImageSource> _images = [];

        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <inheritdoc/>
        public int Count => _images.Count;

        /// <inheritdoc/>
        public IEnumerable<TKey> Keys => _images.Keys;

        /// <inheritdoc/>
        public IEnumerable<ImageSource> Values => _images.Values;

        /// <inheritdoc/>
        public ImageSource this[TKey key] => _images[key];

        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Adds an image to the collection.
        /// </summary>
        /// <param name="key">The image key.</param>
        /// <param name="image">The image resource.</param>
        public void Add(TKey key, ImageSource image)
        {
            ArgumentNullException.ThrowIfNull(image);
            _images.Add(key, image);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes an image from the collection.
        /// </summary>
        /// <param name="key">The image key.</param>
        /// <returns>true if the image was removed; otherwise, false.</returns>
        public bool Remove(TKey key)
        {
            return _images.Remove(key);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Determines whether the collection contains the specified key.
        /// </summary>
        /// <param name="key">The image key.</param>
        /// <returns>true if the key exists; otherwise, false.</returns>
        public bool ContainsKey(TKey key)
        {
            return _images.ContainsKey(key);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Attempts to retrieve an image by its key.
        /// </summary>
        /// <param name="key">The image key.</param>
        /// <param name="value">Receives the image resource if found.</param>
        /// <returns>true if the image was found; otherwise, false.</returns>
        public bool TryGetValue(TKey key, out ImageSource value)
        {
            return _images.TryGetValue(key, out value!);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns an enumerator for the image collection.
        /// </summary>
        public IEnumerator<KeyValuePair<TKey, ImageSource>> GetEnumerator()
        {
            return _images.GetEnumerator();
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Returns an enumerator for the image collection.
        /// </summary>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
