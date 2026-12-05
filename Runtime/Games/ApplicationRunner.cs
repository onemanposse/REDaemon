using REDaemon.Core.Configuration;
using REDaemon.Runtime.VR;

namespace REDaemon.Runtime
{
    /// <summary>
    ///     Manages the execution lifecycle of selected applications.
    /// </summary>
    public sealed class ApplicationRunner
    {
        private readonly IReadOnlyDictionary<VRRuntime, IVRRuntimeProvider> _runtimeProviders;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Initializes a new application runner.
        /// </summary>
        /// <param name="runtimeProviders">The available VR runtime providers.</param>
        public ApplicationRunner(IEnumerable<IVRRuntimeProvider> runtimeProviders)
        {
            ArgumentNullException.ThrowIfNull(runtimeProviders);

            _runtimeProviders = runtimeProviders.ToDictionary(
                provider => provider.Runtime);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Launches an application and waits for its termination.
        /// </summary>
        /// <param name="game">The selected game installation.</param>
        /// <param name="options">The application launch options.</param>
        /// <param name="prepare">Optional additional preparation performed before launching.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The application's exit code.</returns>
        public async Task<int> RunAsync(
            DiscoveredGame game,
            ApplicationLaunchOptions options,
            Func<CreatedSymbolicLinks, CancellationToken, Task>? prepare = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(game);
            ArgumentNullException.ThrowIfNull(options);

            string executablePath = Path.GetFullPath(game.ExecutablePath);

            if (!File.Exists(executablePath))
            {
                throw new FileNotFoundException(
                    "The application executable could not be found.",
                    executablePath);
            }

            CreatedSymbolicLinks symbolicLinks = new();

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (options.Runtime != VRRuntime.None)
                {
                    if (!_runtimeProviders.TryGetValue(
                        options.Runtime,
                        out IVRRuntimeProvider? provider))
                    {
                        throw new InvalidOperationException(
                            $"No provider is registered for runtime '{options.Runtime}'.");
                    }

                    await provider.PrepareAsync(
                        game,
                        symbolicLinks,
                        cancellationToken);
                }

                if (prepare is not null)
                {
                    await prepare(symbolicLinks, cancellationToken);
                }

                cancellationToken.ThrowIfCancellationRequested();

                ProcessStartInfo startInfo = new()
                {
                    FileName = executablePath,
                    WorkingDirectory = Path.GetDirectoryName(executablePath)!,
                    UseShellExecute = false
                };

                foreach (string argument in options.Arguments)
                {
                    startInfo.ArgumentList.Add(argument);
                }

                using Process process = new()
                {
                    StartInfo = startInfo
                };

                if (!process.Start())
                {
                    throw new InvalidOperationException(
                        "The application process could not be started.");
                }

                await process.WaitForExitAsync();

                return process.ExitCode;
            }
            finally
            {
                if (options.RemoveSymbolicLinks)
                {
                    symbolicLinks.Dispose();
                }
            }
        }
    }
}
