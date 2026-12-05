namespace REDaemon.Core.Configuration
{
    /// <summary>
    ///     Represents the REDaemon game catalog.
    /// </summary>
    public sealed class GameCatalog
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the catalog schema version.
        /// </summary>
        public int SchemaVersion { get; set; } = 1;

        /// <summary>
        ///     Gets or sets the catalog game definitions.
        /// </summary>
        public List<GameDefinition> Games { get; set; } = [];
    }
}
