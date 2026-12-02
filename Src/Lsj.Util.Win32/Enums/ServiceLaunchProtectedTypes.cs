namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Service launch protected types
    /// </summary>
    public enum ServiceLaunchProtectedTypes : uint
    {
        /// <summary>
        /// SERVICE_LAUNCH_PROTECTED_NONE
        /// </summary>
        SERVICE_LAUNCH_PROTECTED_NONE = 0,

        /// <summary>
        /// SERVICE_LAUNCH_PROTECTED_WINDOWS
        /// </summary>
        SERVICE_LAUNCH_PROTECTED_WINDOWS = 1,

        /// <summary>
        /// SERVICE_LAUNCH_PROTECTED_WINDOWS_LIGHT
        /// </summary>
        SERVICE_LAUNCH_PROTECTED_WINDOWS_LIGHT = 2,

        /// <summary>
        /// SERVICE_LAUNCH_PROTECTED_ANTIMALWARE_LIGHT
        /// </summary>
        SERVICE_LAUNCH_PROTECTED_ANTIMALWARE_LIGHT = 3,
    }
}
