using Lsj.Util.Win32.BaseTypes;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.Shell32;

namespace Lsj.Util.Win32.Structs
{
    /// <summary>
    /// <para>
    /// Contains a set of flags that indicate the current Shell settings.
    /// This structure is used with the <see cref="SHGetSettings"/> function.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/shlobj_core/ns-shlobj_core-shellflagstate"/>
    /// </para>
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct SHELLFLAGSTATE
    {
        private uint _value;

#pragma warning disable IDE1006
        /// <summary>
        /// Nonzero if the Show All Files option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fShowAllObjects
        {
            readonly get => ((_value >> 0) & 1u) != 0;
            set => _value = (_value & ~(1u << 0)) | ((value ? 1u : 0u) << 0);
        }

        /// <summary>
        /// Nonzero if the Hide extensions for known file types option is disabled, or zero otherwise.
        /// </summary>
        public BOOL fShowExtensions
        {
            readonly get => ((_value >> 1) & 1u) != 0;
            set => _value = (_value & ~(1u << 1)) | ((value ? 1u : 0u) << 1);
        }

        /// <summary>
        /// Nonzero if the Display Delete Confirmation Dialog box in the Recycle Bin is enabled, or zero otherwise.
        /// </summary>
        public BOOL fNoConfirmRecycle
        {
            readonly get => ((_value >> 2) & 1u) != 0;
            set => _value = (_value & ~(1u << 2)) | ((value ? 1u : 0u) << 2);
        }

        /// <summary>
        /// Nonzero if the Don't show hidden files, folders, or drives option is selected, or zero otherwise.
        /// </summary>
        public BOOL fShowSysFiles
        {
            readonly get => ((_value >> 3) & 1u) != 0;
            set => _value = (_value & ~(1u << 3)) | ((value ? 1u : 0u) << 3);
        }

        /// <summary>
        /// Nonzero if the Display encrypted or compressed NTFS files in color option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fShowCompColor
        {
            readonly get => ((_value >> 4) & 1u) != 0;
            set => _value = (_value & ~(1u << 4)) | ((value ? 1u : 0u) << 4);
        }

        /// <summary>
        /// Nonzero if the Double-Click to Open an Item option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fDoubleClickInWebView
        {
            readonly get => ((_value >> 5) & 1u) != 0;
            set => _value = (_value & ~(1u << 5)) | ((value ? 1u : 0u) << 5);
        }

        /// <summary>
        /// Nonzero if the Active Desktop – View as Web Page option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fDesktopHTML
        {
            readonly get => ((_value >> 6) & 1u) != 0;
            set => _value = (_value & ~(1u << 6)) | ((value ? 1u : 0u) << 6);
        }

        /// <summary>
        /// Nonzero if the Classic Style option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fWin95Classic
        {
            readonly get => ((_value >> 7) & 1u) != 0;
            set => _value = (_value & ~(1u << 7)) | ((value ? 1u : 0u) << 7);
        }

        /// <summary>
        /// Nonzero if the Allow All Uppercase Names option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fDontPrettyPath
        {
            readonly get => ((_value >> 8) & 1u) != 0;
            set => _value = (_value & ~(1u << 8)) | ((value ? 1u : 0u) << 8);
        }

        /// <summary>
        /// <para>
        /// Nonzero if the Show File Attributes in Detail View option is enabled, or zero otherwise.
        /// </para>
        /// <para>
        /// Windows Vista and later. Not used.
        /// </para>
        /// </summary>
        public BOOL fShowAttribCol
        {
            readonly get => ((_value >> 9) & 1u) != 0;
            set => _value = (_value & ~(1u << 9)) | ((value ? 1u : 0u) << 9);
        }

        /// <summary>
        /// Nonzero if the Show Map Network Drive Button in Toolbar option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fMapNetDrvBtn
        {
            readonly get => ((_value >> 10) & 1u) != 0;
            set => _value = (_value & ~(1u << 10)) | ((value ? 1u : 0u) << 10);
        }

        /// <summary>
        /// Nonzero if the Show Info Tips for Items in Folders &amp; Desktop option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fShowInfoTip
        {
            readonly get => ((_value >> 11) & 1u) != 0;
            set => _value = (_value & ~(1u << 11)) | ((value ? 1u : 0u) << 11);
        }

        /// <summary>
        /// Nonzero if the Show Desktop Icons option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fHideIcons
        {
            readonly get => ((_value >> 12) & 1u) != 0;
            set => _value = (_value & ~(1u << 12)) | ((value ? 1u : 0u) << 12);
        }

        /// <summary>
        /// Windows Vista and later:
        /// Nonzero if the Use checkboxes to select items option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fAutoCheckSelect
        {
            readonly get => ((_value >> 13) & 1u) != 0;
            set => _value = (_value & ~(1u << 13)) | ((value ? 1u : 0u) << 13);
        }

        /// <summary>
        /// Windows Vista and later:
        /// Nonzero if the Always show icons, never thumbnails option is enabled, or zero otherwise.
        /// </summary>
        public BOOL fIconsOnly
        {
            readonly get => ((_value >> 14) & 1u) != 0;
            set => _value = (_value & ~(1u << 14)) | ((value ? 1u : 0u) << 14);
        }

        /// <summary>
        /// For Windows Vista this bitfield is 1, otherwise member this is not used.
        /// </summary>
        public UINT fRestFlags
        {
            readonly get => (_value >> 15) & 1u;
            set => _value = (_value & ~(1u << 15)) | (((uint)value & 1u) << 15);
        }
#pragma warning restore IDE1006
    }
}
