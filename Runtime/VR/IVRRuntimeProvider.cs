using REDaemon.Core.Configuration;

namespace REDaemon.Runtime.VR
{
    /// <summary>
    ///     Defines the interface for virtual reality runtime integration.
    /// </summary>
    public interface IVRRuntimeProvider
    {
        /// <summary>
        ///     Gets the runtime supported by this provider.
        /// </summary>
        VRRuntime Runtime
        {
            get;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Prepares the runtime environment for an application.
        /// </summary>
        /// <param name="game">The selected game installation.</param>
        /// <param name="symbolicLinks">The symbolic link tracker.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        Task PrepareAsync(
            DiscoveredGame game,
            CreatedSymbolicLinks symbolicLinks,
            CancellationToken cancellationToken);
    }
}
