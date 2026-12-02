using System;
using static Lsj.Util.Win32.Advapi32;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// <see cref="ReadEventLog"/> Flags
    /// </summary>
    [Flags]
    public enum ReadEventLogFlags : uint
    {
        /// <summary>
        /// EVENTLOG_SEEK_READ
        /// </summary>
        EVENTLOG_SEEK_READ = 0x0002,

        /// <summary>
        /// EVENTLOG_SEQUENTIAL_READ
        /// </summary>
        EVENTLOG_SEQUENTIAL_READ = 0x0002,

        /// <summary>
        /// EVENTLOG_FORWARDS_READ
        /// </summary>
        EVENTLOG_FORWARDS_READ = 0x0004,

        /// <summary>
        /// EVENTLOG_BACKWARDS_READ
        /// </summary>
        EVENTLOG_BACKWARDS_READ = 0x0008,
    }
}
