using Lsj.Util.Win32.BaseTypes;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.BaseTypes.BOOL;

namespace Lsj.Util.Win32.Structs
{
    /// <summary>
    /// <para>
    /// Indicates whether the event log is full.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-eventlog_full_information"/>
    /// </para>
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct EVENTLOG_FULL_INFORMATION
    {
        /// <summary>
        /// Indicates whether the event log is full. If the log is full, this member is <see cref="TRUE"/>.
        /// Otherwise, it is <see cref="FALSE"/>.
        /// </summary>
        public DWORD dwFull;
    }
}
