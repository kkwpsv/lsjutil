using System;
using static Lsj.Util.Win32.Advapi32;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// <see cref="RegNotifyChangeKeyValue"/> filters
    /// </summary>
    [Flags]
    public enum RegNotifyChangeKeyValueFilters : uint
    {
        /// <summary>
        /// REG_NOTIFY_CHANGE_NAME
        /// </summary>
        REG_NOTIFY_CHANGE_NAME = 0x00000001,

        /// <summary>
        /// REG_NOTIFY_CHANGE_ATTRIBUTES
        /// </summary>
        REG_NOTIFY_CHANGE_ATTRIBUTES = 0x00000002,

        /// <summary>
        /// REG_NOTIFY_CHANGE_LAST_SET
        /// </summary>
        REG_NOTIFY_CHANGE_LAST_SET = 0x00000004,

        /// <summary>
        /// REG_NOTIFY_CHANGE_SECURITY
        /// </summary>
        REG_NOTIFY_CHANGE_SECURITY = 0x00000008,

        /// <summary>
        /// REG_NOTIFY_THREAD_AGNOSTIC
        /// </summary>
        REG_NOTIFY_THREAD_AGNOSTIC = 0x10000000,
    }
}
