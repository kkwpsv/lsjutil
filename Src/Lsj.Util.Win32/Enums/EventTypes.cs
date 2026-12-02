namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Event types
    /// </summary>
    public enum EventTypes : ushort
    {
        /// <summary>
        /// EVENTLOG_SUCCESS
        /// </summary>
        EVENTLOG_SUCCESS = 0x0000,

        /// <summary>
        /// EVENTLOG_ERROR_TYPE
        /// </summary>
        EVENTLOG_ERROR_TYPE = 0x0001,

        /// <summary>
        /// EVENTLOG_AUDIT_FAILURE
        /// </summary>
        EVENTLOG_AUDIT_FAILURE = 0x0010,

        /// <summary>
        /// EVENTLOG_AUDIT_SUCCESS
        /// </summary>
        EVENTLOG_AUDIT_SUCCESS = 0x0008,

        /// <summary>
        /// EVENTLOG_INFORMATION_TYPE
        /// </summary>
        EVENTLOG_INFORMATION_TYPE = 0x0004,

        /// <summary>
        /// EVENTLOG_WARNING_TYPE
        /// </summary>
        EVENTLOG_WARNING_TYPE = 0x0002,
    }
}
