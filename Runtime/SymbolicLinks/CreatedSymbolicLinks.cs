namespace REDaemon.Runtime
{
    /// <summary>
    ///     Tracks symbolic links created by REDaemon during an application session.
    /// </summary>
    public sealed class CreatedSymbolicLinks : IDisposable
    {
        private readonly List<string> _links = [];

        private bool _disposed;

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Creates a file symbolic link or validates an existing destination.
        /// </summary>
        /// <param name="linkPath">The destination path.</param>
        /// <param name="targetPath">The target file path.</param>
        /// <returns>
        ///     <see langword="true"/> if the destination is usable; otherwise,
        ///     <see langword="false"/>.
        /// </returns>
        public bool CreateFileLink(string linkPath, string targetPath)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            ArgumentException.ThrowIfNullOrWhiteSpace(linkPath);
            ArgumentException.ThrowIfNullOrWhiteSpace(targetPath);

            linkPath = Path.GetFullPath(linkPath);
            targetPath = Path.GetFullPath(targetPath);

            if (!File.Exists(targetPath))
            {
                throw new FileNotFoundException(
                    "The symbolic link target could not be found.",
                    targetPath);
            }

            if (Directory.Exists(linkPath))
            {
                return false;
            }

            FileInfo existingFile = new(linkPath);

            if (File.Exists(linkPath) || existingFile.LinkTarget is not null)
            {
                using FileStream existingStream = File.OpenRead(linkPath);
                using FileStream targetStream = File.OpenRead(targetPath);

                byte[] existingHash = SHA256.HashData(existingStream);
                byte[] targetHash = SHA256.HashData(targetStream);

                return CryptographicOperations.FixedTimeEquals(
                    existingHash,
                    targetHash);
            }

            try
            {
                File.CreateSymbolicLink(linkPath, targetPath);
                _links.Add(linkPath);

                return true;
            }
            catch (IOException) when (File.Exists(linkPath) || Directory.Exists(linkPath))
            {
                return CreateFileLink(linkPath, targetPath);
            }
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Creates and tracks a directory symbolic link if the destination does not exist.
        /// </summary>
        public bool CreateDirectoryLink(string linkPath, string targetPath)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (File.Exists(linkPath) || Directory.Exists(linkPath))
            {
                return false;
            }

            Directory.CreateSymbolicLink(linkPath, targetPath);

            _links.Add(linkPath);

            return true;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes all symbolic links created during this session.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            for (int i = _links.Count - 1; i >= 0; i--)
            {
                try
                {
                    FileAttributes attributes = File.GetAttributes(_links[i]);

                    if ((attributes & FileAttributes.ReparsePoint) == 0)
                    {
                        continue;
                    }

                    FileSystemInfo link = (attributes & FileAttributes.Directory) != 0
                        ? new DirectoryInfo(_links[i])
                        : new FileInfo(_links[i]);

                    if (link.LinkTarget is not null)
                    {
                        link.Delete();
                    }
                }
                catch (FileNotFoundException)
                {
                }
                catch (DirectoryNotFoundException)
                {
                }
            }

            _links.Clear();
        }
    }
}
