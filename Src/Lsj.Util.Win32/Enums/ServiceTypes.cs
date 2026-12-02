namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Service types
    /// </summary>
    public enum ServiceTypes : uint
    {
        /// <summary>
        /// SERVICE_FILE_SYSTEM_DRIVER
        /// </summary>
        SERVICE_FILE_SYSTEM_DRIVER = 0x00000002,

        /// <summary>
        /// SERVICE_KERNEL_DRIVER
        /// </summary>
        SERVICE_KERNEL_DRIVER = 0x00000001,

        /// <summary>
        /// SERVICE_WIN32_OWN_PROCESS
        /// </summary>
        SERVICE_WIN32_OWN_PROCESS = 0x00000010,

        /// <summary>
        /// SERVICE_WIN32_SHARE_PROCESS
        /// </summary>
        SERVICE_WIN32_SHARE_PROCESS = 0x00000020,

        /// <summary>
        /// SERVICE_USER_OWN_PROCESS
        /// </summary>
        SERVICE_USER_OWN_PROCESS = 0x00000050,

        /// <summary>
        /// SERVICE_USER_SHARE_PROCESS
        /// </summary>
        SERVICE_USER_SHARE_PROCESS = 0x00000060,

        /// <summary>
        /// SERVICE_INTERACTIVE_PROCESS
        /// </summary>
        SERVICE_INTERACTIVE_PROCESS = 0x00000100,
    }
}
