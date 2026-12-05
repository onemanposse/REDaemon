namespace REDaemon.Core.Configuration
{
    /// <summary>
    ///     Represents a game entry in the REDaemon game catalog.
    /// </summary>
    public sealed class GameDefinition
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the unique game identifier.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the display name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the date on which the game was released in the U.S.
        /// </summary>
        public DateOnly? Release { get; set; } = null;

        /// <summary>
        ///     Gets or sets the installation directory of the game.
        /// </summary>
        public string Directory { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the executable filenames used to identify the game.
        /// </summary>
        public List<string> Executables { get; set; } = [];

        /// <summary>
        ///     Gets or sets whether the game is supported by REFramework.
        /// </summary>
        public bool Supported
        {
            get; set;
        }

        /// <summary>
        ///     Gets or sets the box art filename.
        /// </summary>
        public string BoxArt { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the amount of time the game has been running.
        /// </summary>
        public TimeSpan RunningTime { get; set; } = TimeSpan.Zero;
    }
}
