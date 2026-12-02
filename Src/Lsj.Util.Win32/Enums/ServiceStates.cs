namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Service states
    /// </summary>
    public enum ServiceStates : uint
    {
        /// <summary>
        /// SERVICE_CONTINUE_PENDING
        /// </summary>
        SERVICE_CONTINUE_PENDING = 0x00000005,

        /// <summary>
        ///SERVICE_PAUSE_PENDING
        /// </summary>
        SERVICE_PAUSE_PENDING = 0x00000006,

        /// <summary>
        /// SERVICE_PAUSED
        /// </summary>
        SERVICE_PAUSED = 0x00000007,

        /// <summary>
        /// SERVICE_RUNNING
        /// </summary>
        SERVICE_RUNNING = 0x00000004,

        /// <summary>
        /// SERVICE_START_PENDING
        /// </summary>
        SERVICE_START_PENDING = 0x00000002,

        /// <summary>
        /// SERVICE_STOP_PENDING
        /// </summary>
        SERVICE_STOP_PENDING = 0x00000003,

        /// <summary>
        /// SERVICE_STOPPED
        /// </summary>
        SERVICE_STOPPED = 0x00000001,
    }
}
