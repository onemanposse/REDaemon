namespace REDaemon.Runtime.VR
{
    /// <summary>
    ///     Identifies the virtual reality runtime.
    /// </summary>
    public enum VRRuntime
    {
        /// <summary>Indicates that no VR runtime is selected.</summary>
        None,
        /// <summary>Provides access to the OpenVR API.</summary>
        OpenVR,
        /// <summary>Provides OpenXR integration.</summary>
        OpenXR
    }
}
