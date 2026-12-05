using REDaemon.Runtime.VR;

namespace REDaemon.Runtime
{
    /// <summary>
    ///     Defines the options used when launching an application.
    /// </summary>
    public sealed class ApplicationLaunchOptions
    {
        /// <summary>
        ///     Gets or sets the VR runtime selection.
        /// </summary>
        public VRRuntime Runtime
        {
            get; set;
        }

        /// <summary>
        ///     Gets or sets whether REDaemon-created symbolic links are removed after execution.
        /// </summary>
        public bool RemoveSymbolicLinks { get; set; } = true;

        /// <summary>
        ///     Gets the application command-line arguments.
        /// </summary>
        public List<string> Arguments { get; } = [];
    }
}
