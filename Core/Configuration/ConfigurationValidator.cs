namespace REDaemon.Core.Configuration
{
    /// <summary>
    ///     Validates application configuration data.
    /// </summary>
    public static class ConfigurationValidator
    {
        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Validates application settings.
        /// </summary>
        /// <param name="settings">The settings to validate.</param>
        /// <returns>A collection of validation errors.</returns>
        public static List<string> Validate(AppSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            List<string> errors = [];

            if (settings.SchemaVersion != 1)
            {
                errors.Add(
                    $"Unsupported settings schema version: {settings.SchemaVersion}.");
            }

            if (settings.SearchDirectories is null)
            {
                errors.Add("SearchDirectories cannot be null.");
            }
            else
            {
                for (int i = 0; i < settings.SearchDirectories.Count; i++)
                {
                    if (string.IsNullOrWhiteSpace(settings.SearchDirectories[i]))
                    {
                        errors.Add(
                            $"SearchDirectories[{i}] cannot be null or empty.");
                    }
                }
            }

            return errors;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Validates the game catalog.
        /// </summary>
        /// <param name="catalog">The game catalog to validate.</param>
        /// <returns>A collection of validation errors.</returns>
        public static List<string> Validate(GameCatalog catalog)
        {
            ArgumentNullException.ThrowIfNull(catalog);

            List<string> errors = [];

            if (catalog.SchemaVersion != 1)
            {
                errors.Add(
                    $"Unsupported game catalog schema version: {catalog.SchemaVersion}.");
            }

            if (catalog.Games is null)
            {
                errors.Add("Games cannot be null.");
                return errors;
            }

            HashSet<string> gameIds = new(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < catalog.Games.Count; i++)
            {
                GameDefinition? game = catalog.Games[i];

                if (game is null)
                {
                    errors.Add($"Games[{i}] cannot be null.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(game.Id))
                {
                    errors.Add($"Games[{i}].Id cannot be null or empty.");
                }
                else if (!gameIds.Add(game.Id))
                {
                    errors.Add($"Games[{i}].Id '{game.Id}' is duplicated.");
                }

                if (string.IsNullOrWhiteSpace(game.Name))
                {
                    errors.Add($"Games[{i}].Name cannot be null or empty.");
                }

                if (game.Executables is null)
                {
                    errors.Add($"Games[{i}].Executables cannot be null.");
                }
                else
                {
                    for (int j = 0; j < game.Executables.Count; j++)
                    {
                        if (string.IsNullOrWhiteSpace(game.Executables[j]))
                        {
                            errors.Add(
                                $"Games[{i}].Executables[{j}] cannot be null or empty.");
                        }
                    }
                }
            }

            return errors;
        }
    }
}
