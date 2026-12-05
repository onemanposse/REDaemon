namespace REDaemon.UI
{

    /// <summary>
    ///     Represents an object that can be updated.
    /// </summary>
    public interface IUpdatable
    {
        /// <summary>
        ///     Indicates whether the current object's state can be updated.
        /// </summary>
        bool Enabled { get; set; }

        /// <summary>
        ///     Updates state based on the elapsed time.
        /// </summary>
        /// <param name="elapsed">The elapsed time since the previous update.</param>
        void Update(TimeSpan elapsed);
    }
}
