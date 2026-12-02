using System;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Service control codes accepted
    /// </summary>
    [Flags]
    public enum ServiceControlCodesAccepted : uint
    {
        /// <summary>
        /// SERVICE_ACCEPT_STOP
        /// </summary>
        SERVICE_ACCEPT_STOP = 0x00000001,

        /// <summary>
        /// SERVICE_ACCEPT_PAUSE_CONTINUE
        /// </summary>
        SERVICE_ACCEPT_PAUSE_CONTINUE = 0x00000002,

        /// <summary>
        /// SERVICE_ACCEPT_SHUTDOWN
        /// </summary>
        SERVICE_ACCEPT_SHUTDOWN = 0x00000004,

        /// <summary>
        /// SERVICE_ACCEPT_PARAMCHANGE
        /// </summary>
        SERVICE_ACCEPT_PARAMCHANGE = 0x00000008,

        /// <summary>
        /// SERVICE_ACCEPT_NETBINDCHANGE
        /// </summary>
        SERVICE_ACCEPT_NETBINDCHANGE = 0x00000010,

        /// <summary>
        /// SERVICE_ACCEPT_HARDWAREPROFILECHANGE
        /// </summary>
        SERVICE_ACCEPT_HARDWAREPROFILECHANGE = 0x00000020,

        /// <summary>
        /// SERVICE_ACCEPT_POWEREVENT
        /// </summary>
        SERVICE_ACCEPT_POWEREVENT = 0x00000040,

        /// <summary>
        /// SERVICE_ACCEPT_SESSIONCHANGE
        /// </summary>
        SERVICE_ACCEPT_SESSIONCHANGE = 0x00000080,

        /// <summary>
        /// SERVICE_ACCEPT_PRESHUTDOWN
        /// </summary>
        SERVICE_ACCEPT_PRESHUTDOWN = 0x00000100,

        /// <summary>
        /// SERVICE_ACCEPT_TIMECHANGE
        /// </summary>
        SERVICE_ACCEPT_TIMECHANGE = 0x00000200,

        /// <summary>
        /// SERVICE_ACCEPT_TRIGGEREVENT
        /// </summary>
        SERVICE_ACCEPT_TRIGGEREVENT = 0x00000400,

        /// <summary>
        /// SERVICE_ACCEPT_USER_LOGOFF
        /// </summary>
        SERVICE_ACCEPT_USER_LOGOFF = 0x00000800,

        /// <summary>
        /// SERVICE_ACCEPT_USERMODEREBOOT
        /// </summary>
        SERVICE_ACCEPT_USERMODEREBOOT = 0x00000800,

        /// <summary>
        /// SERVICE_ACCEPT_LOWRESOURCES
        /// </summary>
        SERVICE_ACCEPT_LOWRESOURCES = 0x00002000,

        /// <summary>
        /// SERVICE_ACCEPT_SYSTEMLOWRESOURCES
        /// </summary>
        SERVICE_ACCEPT_SYSTEMLOWRESOURCES = 0x00004000,
    }
}
