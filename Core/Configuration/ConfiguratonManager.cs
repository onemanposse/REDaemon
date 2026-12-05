namespace REDaemon.Core.Configuration
{
    /// <summary>
    ///     Loads application configuration from JSON files.
    /// </summary>
    public static class ConfigurationManager
    {
        //==================================================================================================
        //  Fields
        //==================================================================================================

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Loads application settings from settings.json.
        ///     Returns default settings if the file does not exist.
        /// </summary>
        /// <returns>The loaded application settings.</returns>
        public static AppSettings LoadSettings()
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "settings.json");

            if (!File.Exists(filePath))
            {
                return new AppSettings();
            }

            string json = File.ReadAllText(filePath);

            AppSettings? settings =
                JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);

            return settings ?? throw new InvalidDataException(
                "The settings.json file contains null configuration data.");
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Saves application settings to the settings.json file in the application's base directory.
        /// </summary>
        /// <param name="settings">The application settings to serialize and save.</param>
        /// <remarks>The settings file is written to <c>AppContext.BaseDirectory/settings.json</c>.</remarks>
        public static void SaveSettings(AppSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "settings.json");

            string json = JsonSerializer.Serialize(
                settings,
                JsonOptions);

            File.WriteAllText(filePath, json);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Loads the game catalog from games.json.
        /// </summary>
        /// <returns>The loaded game catalog.</returns>
        public static GameCatalog LoadGameCatalog()
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "games.json");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The games.json file could not be found.",
                    filePath);
            }

            string json = File.ReadAllText(filePath);

            GameCatalog? catalog =
                JsonSerializer.Deserialize<GameCatalog>(json, JsonOptions);

            return catalog ?? throw new InvalidDataException(
                "The games.json file contains null configuration data.");
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Saves the game catalog to games.json.
        /// </summary>
        /// <param name="catalog">The game catalog to save.</param>
        public static void SaveGameCatalog(GameCatalog catalog)
        {
            ArgumentNullException.ThrowIfNull(catalog);

            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "games.json");

            string json = JsonSerializer.Serialize(
                catalog,
                JsonOptions);

            File.WriteAllText(filePath, json);
        }
    }
}
