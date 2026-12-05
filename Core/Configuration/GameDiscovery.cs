
namespace REDaemon.Core.Configuration
{
    /// <summary>
    ///     Represents an installed game discovered on the system.
    /// </summary>
    /// <param name="Definition">The corresponding game catalog definition.</param>
    /// <param name="ExecutablePath">The full path to the discovered executable.</param>
    public sealed record DiscoveredGame(
        GameDefinition Definition,
        string ExecutablePath)
    {
        /// <summary>
        ///     Gets the installation directory of the game.
        /// </summary>
        public string Directory =>
            Path.GetDirectoryName(ExecutablePath) ?? string.Empty;
    }

    //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    /// <summary>
    ///     Discovers installed games using the configured search directories and game catalog.
    /// </summary>
    public static class GameDiscovery
    {
        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Searches configured directories for executables matching catalog entries.
        /// </summary>
        /// <param name="settings">Application settings containing search directories.</param>
        /// <param name="catalog">The game catalog containing executable definitions.</param>
        /// <returns>A collection of discovered game installations.</returns>
        public static List<DiscoveredGame> Discover(
            AppSettings settings,
            GameCatalog catalog)
        {
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(catalog);

            List<DiscoveredGame> discoveredGames = [];

            Dictionary<string, GameDefinition> executableLookup =
                new(StringComparer.OrdinalIgnoreCase);

            foreach (GameDefinition game in catalog.Games)
            {
                foreach (string executable in game.Executables)
                {
                    string fileName = Path.GetFileName(executable);

                    if (!string.IsNullOrWhiteSpace(fileName))
                    {
                        executableLookup.TryAdd(fileName, game);
                    }
                }
            }

            HashSet<string> discoveredPaths =
                new(StringComparer.OrdinalIgnoreCase);

            foreach (string directory in settings.SearchDirectories)
            {
                if (!Directory.Exists(directory))
                {
                    continue;
                }

                EnumerationOptions options = new()
                {
                    RecurseSubdirectories = true,
                    IgnoreInaccessible = true,
                    ReturnSpecialDirectories = false
                };

                foreach (string filePath in Directory.EnumerateFiles(
                    directory,
                    "*",
                    options))
                {
                    string fileName = Path.GetFileName(filePath);

                    if (!executableLookup.TryGetValue(fileName, out GameDefinition? game))
                    {
                        continue;
                    }

                    string fullPath = Path.GetFullPath(filePath);

                    if (!discoveredPaths.Add(fullPath))
                    {
                        continue;
                    }

                    discoveredGames.Add(new DiscoveredGame(game, fullPath));
                }
            }

            return discoveredGames;
        }
    }
}
