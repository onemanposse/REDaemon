using REDaemon.Core.Configuration;

namespace REDaemon.Runtime.VR
{
    /// <summary>
    ///     Provides OpenXR runtime integration.
    /// </summary>
    public sealed class OpenXRRuntimeProvider : IVRRuntimeProvider
    {
        private const string RuntimeFileName = "openxr_loader.dll";

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the runtime supported by this provider.
        /// </summary>
        public VRRuntime Runtime => VRRuntime.OpenXR;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Prepares the OpenXR runtime environment.
        /// </summary>
        /// <param name="game">The selected game installation.</param>
        /// <param name="symbolicLinks">The symbolic link tracker.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task PrepareAsync(
            DiscoveredGame game,
            CreatedSymbolicLinks symbolicLinks,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(game);
            ArgumentNullException.ThrowIfNull(symbolicLinks);

            cancellationToken.ThrowIfCancellationRequested();

            string runtimePath = Path.Combine(
                AppContext.BaseDirectory,
                "Runtime",
                RuntimeFileName);

            string executablePath = Path.GetFullPath(game.ExecutablePath);
            string gameDirectory = Path.GetDirectoryName(executablePath)!;
            string linkPath = Path.Combine(gameDirectory, RuntimeFileName);

            if (!symbolicLinks.CreateFileLink(linkPath, runtimePath))
            {
                throw new IOException(
                    $"The OpenXR runtime destination '{linkPath}' contains an incompatible file.");
            }

            return Task.CompletedTask;
        }
    }
}
