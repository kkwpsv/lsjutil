using Lsj.Util.Win32.BaseTypes;
using Lsj.Util.Win32.Callbacks;
using Lsj.Util.Win32.Enums;
using System.Runtime.InteropServices;

namespace Lsj.Util.Win32.Structs
{
    /// <summary>
    /// TP_CALLBACK_ENVIRON
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct TP_CALLBACK_ENVIRON
    {
        /// <summary>
        /// Version
        /// </summary>
        public TP_VERSION Version;

        /// <summary>
        /// Pool
        /// </summary>
        public PTP_POOL Pool;

        /// <summary>
        /// CleanupGroup
        /// </summary>
        public PTP_CLEANUP_GROUP CleanupGroup;

        /// <summary>
        /// CleanupGroupCancelCallback
        /// </summary>
        public PTP_CLEANUP_GROUP_CANCEL_CALLBACK CleanupGroupCancelCallback;

        /// <summary>
        /// RaceDll
        /// </summary>
        public PVOID RaceDll;

        /// <summary>
        /// ActivationContext
        /// </summary>
        public nint ActivationContext;

        /// <summary>
        /// FinalizationCallback
        /// </summary>
        public PTP_SIMPLE_CALLBACK FinalizationCallback;

        /// <summary>
        /// 
        /// </summary>
        public TP_CALLBACK_ENVIRON_u u;

        /// <summary>
        /// CallbackPriority
        /// </summary>
        public ThreadPoolCallbackPriorities CallbackPriority;

        /// <summary>
        /// Size
        /// </summary>
        public DWORD Size;

        /// <summary>
        /// 
        /// </summary>
        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        public struct TP_CALLBACK_ENVIRON_u
        {
            /// <summary>
            /// Flags
            /// </summary>
            [FieldOffset(0)]
            public DWORD Flags;

            /// <summary>
            /// s
            /// </summary>
            [FieldOffset(0)]
            public TP_CALLBACK_ENVIRON_u_s s;
        }

        /// <summary>
        /// 
        /// </summary>
        public struct TP_CALLBACK_ENVIRON_u_s
        {
            private uint _value;

            /// <summary>
            /// LongFunction
            /// </summary>
            public DWORD LongFunction
            {
                readonly get => (_value >> 0) & 1u;
                set => _value = (_value & ~(1u << 0)) | (((uint)value & 1u) << 0);
            }

            /// <summary>
            /// Persistent
            /// </summary>
            public DWORD Persistent
            {
                readonly get => (_value >> 1) & 1u;
                set => _value = (_value & ~(1u << 1)) | (((uint)value & 1u) << 1);
            }

            /// <summary>
            /// Private
            /// </summary>
            public DWORD Private
            {
                readonly get => (_value >> 2) & 0x3FFFFFFFu;
                set => _value = (_value & ~(0x3FFFFFFFu << 2)) | (((uint)value & 0x3FFFFFFFu) << 2);
            }
        }
    }
}
