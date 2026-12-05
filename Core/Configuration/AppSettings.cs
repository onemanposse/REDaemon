namespace REDaemon.Core.Configuration
{
    /// <summary>
    ///     Represents REDaemon application settings.
    /// </summary>
    public sealed class AppSettings
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets or sets the settings schema version.
        /// </summary>
        public int SchemaVersion { get; set; } = 1;

        /// <summary>
        ///     Gets or sets the directories searched for game installations.
        /// </summary>
        public List<string> SearchDirectories { get; set; } = [];
    }
}
