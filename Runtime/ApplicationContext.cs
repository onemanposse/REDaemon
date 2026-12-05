using REDaemon.Core.Configuration;

namespace REDaemon.Runtime
{
    /// <summary>
    ///     Contains the initialized application state.
    /// </summary>
    public sealed class ApplicationContext
    {
        //==================================================================================================
        //  Properties
        //==================================================================================================

        /// <summary>
        ///     Gets the application settings.
        /// </summary>
        public AppSettings Settings
        {
            get;
        }

        /// <summary>
        ///     Gets the game catalog.
        /// </summary>
        public GameCatalog GameCatalog
        {
            get;
        }

        /// <summary>
        ///     Gets the discovered game installations.
        /// </summary>
        public IReadOnlyList<DiscoveredGame> DiscoveredGames
        {
            get;
        }


        //==================================================================================================
        //  Construction
        //==================================================================================================

        /// <summary>
        ///     Initializes a new application context.
        /// </summary>
        public ApplicationContext(
            AppSettings settings,
            GameCatalog gameCatalog,
            IReadOnlyList<DiscoveredGame> discoveredGames)
        {
            Settings        = settings;
            GameCatalog     = gameCatalog;
            DiscoveredGames = discoveredGames;
        }


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Saves the current game catalog.
        /// </summary>
        public void SaveGameCatalog()
        {
            ConfigurationManager.SaveGameCatalog(GameCatalog);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Saves the current application settings.
        /// </summary>
        public void SaveSettings()
        {
            ConfigurationManager.SaveSettings(Settings);
        }
    }

    //- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
    
    /// <summary>
    ///     Initializes the application and its configuration.
    /// </summary>
    public static class ApplicationStartup
    {
        /// <summary>
        ///     Loads configuration, validates it, and discovers installed games.
        /// </summary>
        /// <returns>The initialized application context.</returns>
        public static ApplicationContext Initialize()
        {
            AppSettings settings = ConfigurationManager.LoadSettings();
            GameCatalog gameCatalog = ConfigurationManager.LoadGameCatalog();

            List<string> errors = [];

            errors.AddRange(ConfigurationValidator.Validate(settings));
            errors.AddRange(ConfigurationValidator.Validate(gameCatalog));

            if (errors.Count > 0)
            {
                throw new InvalidDataException(
                    "Application configuration is invalid:\n" +
                    string.Join("\n", errors));
            }

            List<DiscoveredGame> discoveredGames =
                GameDiscovery.Discover(settings, gameCatalog);

            return new ApplicationContext(
                settings,
                gameCatalog,
                discoveredGames);
        }
    }
}
