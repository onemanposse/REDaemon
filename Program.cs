#pragma warning disable IDE0060

using System.Windows.Forms;

using REDaemon.Runtime;
using REDaemon.Runtime.VR;
using ApplicationContext = REDaemon.Runtime.ApplicationContext;

namespace REDaemon
{
    internal static class Program
    {
        private static readonly string FrameworkPath =
            Path.Combine(AppContext.BaseDirectory, "REFramework");

        //==================================================================================================
        //  Entry Point
        //==================================================================================================

        /// <summary>
        ///     Application entry point.
        /// </summary>
        private static void Main(string[] args)
        {
            ApplicationContext context = ApplicationStartup.Initialize();

            Application.Run(new MainForm(context));
        }

        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        /// Deploys REFramework and the selected VR runtime into a game directory.
        /// </summary>
        /// <param name="gameDirectory">The game's installation directory.</param>
        /// <param name="runtime">The selected VR runtime.</param>
        public static void Deploy(string gameDirectory, VRRuntime runtime)
        {
            string loaderPath = Path.Combine(FrameworkPath, "dinput8.dll");
            string frameworkDirectory = Path.Combine(FrameworkPath, "reframework");

            EnsureFileLink(
                loaderPath,
                Path.Combine(gameDirectory, "dinput8.dll"));

            EnsureDirectoryLink(
                frameworkDirectory,
                Path.Combine(gameDirectory, "reframework"));

            string runtimeFile = runtime switch
            {
                VRRuntime.OpenVR => "openvr_api.dll",
                VRRuntime.OpenXR => "openxr_loader.dll",
                _ => throw new ArgumentOutOfRangeException(nameof(runtime))
            };

            string runtimeSource = Path.Combine(FrameworkPath, runtimeFile);
            string runtimeDestination = Path.Combine(gameDirectory, runtimeFile);

            EnsureFileLink(runtimeSource, runtimeDestination);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        /// Creates a file symbolic link, leaving existing entries untouched.
        /// </summary>
        /// <param name="target">The link target.</param>
        /// <param name="linkPath">The destination link path.</param>
        private static void EnsureFileLink(string target, string linkPath)
        {
            if (!File.Exists(target))
            {
                throw new FileNotFoundException(
                    "Required deployment file was not found.", target);
            }

            if (File.Exists(linkPath))
            {
                FileInfo existing = new FileInfo(linkPath);

                if (existing.LinkTarget != null &&
                    Path.GetFullPath(existing.ResolveLinkTarget(true)!.FullName) ==
                    Path.GetFullPath(target))
                {
                    return;
                }

                throw new IOException(
                    $"Deployment conflict: {linkPath}");
            }

            File.CreateSymbolicLink(linkPath, Path.GetFullPath(target));
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        /// Creates a directory symbolic link, leaving existing entries untouched.
        /// </summary>
        /// <param name="target">The link target directory.</param>
        /// <param name="linkPath">The destination link path.</param>
        private static void EnsureDirectoryLink(string target, string linkPath)
        {
            if (!Directory.Exists(target))
            {
                throw new DirectoryNotFoundException(
                    $"Required deployment directory was not found: {target}");
            }

            if (Directory.Exists(linkPath))
            {
                DirectoryInfo existing = new DirectoryInfo(linkPath);

                if (existing.LinkTarget != null &&
                    Path.GetFullPath(existing.ResolveLinkTarget(true)!.FullName) ==
                    Path.GetFullPath(target))
                {
                    return;
                }

                throw new IOException(
                    $"Deployment conflict: {linkPath}");
            }

            Directory.CreateSymbolicLink(linkPath, Path.GetFullPath(target));
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Writes the specified message to the console using the specified foreground color.
        /// </summary>
        /// <param name="message">
        ///     The message to write to the console.
        /// </param>
        /// <param name="color">
        ///     The foreground color to use when writing the message.
        /// </param>
        internal static void WriteColor(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
