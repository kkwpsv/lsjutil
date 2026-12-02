namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Service control codes
    /// </summary>
    public enum ServiceControlCodes : uint
    {
        /// <summary>
        /// SERVICE_CONTROL_CONTINUE
        /// </summary>
        SERVICE_CONTROL_CONTINUE = 0x00000003,

        /// <summary>
        /// SERVICE_CONTROL_INTERROGATE
        /// </summary>
        SERVICE_CONTROL_INTERROGATE = 0x00000004,

        /// <summary>
        /// SERVICE_CONTROL_NETBINDADD
        /// </summary>
        SERVICE_CONTROL_NETBINDADD = 0x00000007,

        /// <summary>
        /// SERVICE_CONTROL_NETBINDDISABLE
        /// </summary>
        SERVICE_CONTROL_NETBINDDISABLE = 0x0000000A,

        /// <summary>
        /// SERVICE_CONTROL_NETBINDENABLE
        /// </summary>
        SERVICE_CONTROL_NETBINDENABLE = 0x00000009,

        /// <summary>
        /// SERVICE_CONTROL_NETBINDREMOVE
        /// </summary>
        SERVICE_CONTROL_NETBINDREMOVE = 0x00000008,

        /// <summary>
        /// SERVICE_CONTROL_PARAMCHANGE
        /// </summary>
        SERVICE_CONTROL_PARAMCHANGE = 0x00000006,

        /// <summary>
        /// 0x00000002
        /// </summary>
        SERVICE_CONTROL_PAUSE = 0x00000002,

        /// <summary>
        /// SERVICE_CONTROL_PRESHUTDOWN
        /// </summary>
        SERVICE_CONTROL_PRESHUTDOWN = 0x0000000F,

        /// <summary>
        /// SERVICE_CONTROL_SHUTDOWN
        /// </summary>
        SERVICE_CONTROL_SHUTDOWN = 0x00000005,

        /// <summary>
        /// SERVICE_CONTROL_STOP
        /// </summary>
        SERVICE_CONTROL_STOP = 0x00000001,

        /// <summary>
        /// SERVICE_CONTROL_DEVICEEVENT
        /// </summary>
        SERVICE_CONTROL_DEVICEEVENT = 0x0000000B,

        /// <summary>
        /// SERVICE_CONTROL_HARDWAREPROFILECHANGE
        /// </summary>
        SERVICE_CONTROL_HARDWAREPROFILECHANGE = 0x0000000C,

        /// <summary>
        /// SERVICE_CONTROL_POWEREVENT
        /// </summary>
        SERVICE_CONTROL_POWEREVENT = 0x0000000D,

        /// <summary>
        /// SERVICE_CONTROL_SESSIONCHANGE
        /// </summary>
        SERVICE_CONTROL_SESSIONCHANGE = 0x0000000E,

        /// <summary>
        /// SERVICE_CONTROL_TIMECHANGE
        /// </summary>
        SERVICE_CONTROL_TIMECHANGE = 0x00000010,

        /// <summary>
        /// SERVICE_CONTROL_TRIGGEREVENT
        /// </summary>
        SERVICE_CONTROL_TRIGGEREVENT = 0x00000020,

        /// <summary>
        /// SERVICE_CONTROL_USERMODEREBOOT
        /// </summary>
        SERVICE_CONTROL_USERMODEREBOOT = 0x00000040,
    }
}
