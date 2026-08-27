using Lsj.Util.Win32.BaseTypes;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.Shell32;

namespace Lsj.Util.Win32.Structs
{
    /// <summary>
    /// <para>
    /// Contains the size and item count information retrieved by the <see cref="SHQueryRecycleBin"/> function.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/shellapi/ns-shellapi-shqueryrbinfo"/>
    /// </para>
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct SHQUERYRBINFO
    {
        /// <summary>
        /// The size of the structure, in bytes.
        /// This member must be filled in prior to calling the function.
        /// </summary>
        public DWORD cbSize;

        /// <summary>
        /// The total size of all the objects in the specified Recycle Bin, in bytes.
        /// </summary>
        public long i64Size;

        /// <summary>
        /// The total number of items in the specified Recycle Bin.
        /// </summary>
        public long i64NumItems;
    }
}
