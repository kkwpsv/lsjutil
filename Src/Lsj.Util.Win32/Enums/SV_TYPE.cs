using System;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// SV_TYPE
    /// </summary>
    [Flags]
    public enum SV_TYPE : uint
    {
        /// <summary>
        /// SV_TYPE_WORKSTATION
        /// </summary>
        SV_TYPE_WORKSTATION = 0x00000001,

        /// <summary>
        /// SV_TYPE_SERVER
        /// </summary>
        SV_TYPE_SERVER = 0x00000002,

        /// <summary>
        /// SV_TYPE_SQLSERVER
        /// </summary>
        SV_TYPE_SQLSERVER = 0x00000004,

        /// <summary>
        /// SV_TYPE_DOMAIN_CTRL
        /// </summary>
        SV_TYPE_DOMAIN_CTRL = 0x00000008,

        /// <summary>
        /// SV_TYPE_DOMAIN_BAKCTRL
        /// </summary>
        SV_TYPE_DOMAIN_BAKCTRL = 0x00000010,

        /// <summary>
        /// SV_TYPE_TIME_SOURCE
        /// </summary>
        SV_TYPE_TIME_SOURCE = 0x00000020,

        /// <summary>
        /// SV_TYPE_AFP
        /// </summary>
        SV_TYPE_AFP = 0x00000040,

        /// <summary>
        /// SV_TYPE_NOVELL
        /// </summary>
        SV_TYPE_NOVELL = 0x00000080,

        /// <summary>
        /// SV_TYPE_DOMAIN_MEMBER
        /// </summary>
        SV_TYPE_DOMAIN_MEMBER = 0x00000100,

        /// <summary>
        /// SV_TYPE_PRINTQ_SERVER
        /// </summary>
        SV_TYPE_PRINTQ_SERVER = 0x00000200,

        /// <summary>
        /// SV_TYPE_DIALIN_SERVER
        /// </summary>
        SV_TYPE_DIALIN_SERVER = 0x00000400,

        /// <summary>
        /// SV_TYPE_XENIX_SERVER
        /// </summary>
        SV_TYPE_XENIX_SERVER = 0x00000800,

        /// <summary>
        /// SV_TYPE_SERVER_UNIX
        /// </summary>
        SV_TYPE_SERVER_UNIX = SV_TYPE_XENIX_SERVER,

        /// <summary>
        /// SV_TYPE_NT
        /// </summary>
        SV_TYPE_NT = 0x00001000,

        /// <summary>
        /// SV_TYPE_WFW
        /// </summary>
        SV_TYPE_WFW = 0x00002000,

        /// <summary>
        /// SV_TYPE_SERVER_MFPN
        /// </summary>
        SV_TYPE_SERVER_MFPN = 0x00004000,

        /// <summary>
        /// SV_TYPE_SERVER_NT
        /// </summary>
        SV_TYPE_SERVER_NT = 0x00008000,

        /// <summary>
        /// SV_TYPE_POTENTIAL_BROWSER
        /// </summary>
        SV_TYPE_POTENTIAL_BROWSER = 0x00010000,

        /// <summary>
        /// SV_TYPE_BACKUP_BROWSER
        /// </summary>
        SV_TYPE_BACKUP_BROWSER = 0x00020000,

        /// <summary>
        /// SV_TYPE_MASTER_BROWSER
        /// </summary>
        SV_TYPE_MASTER_BROWSER = 0x00040000,

        /// <summary>
        /// SV_TYPE_DOMAIN_MASTER
        /// </summary>
        SV_TYPE_DOMAIN_MASTER = 0x00080000,

        /// <summary>
        /// SV_TYPE_SERVER_OSF
        /// </summary>
        SV_TYPE_SERVER_OSF = 0x00100000,

        /// <summary>
        /// SV_TYPE_SERVER_VMS
        /// </summary>
        SV_TYPE_SERVER_VMS = 0x00200000,

        /// <summary>
        /// SV_TYPE_WINDOWS
        /// </summary>
        SV_TYPE_WINDOWS = 0x00400000,

        /// <summary>
        /// SV_TYPE_DFS
        /// </summary>
        SV_TYPE_DFS = 0x00800000,

        /// <summary>
        /// SV_TYPE_CLUSTER_NT
        /// </summary>
        SV_TYPE_CLUSTER_NT = 0x01000000,

        /// <summary>
        /// SV_TYPE_TERMINALSERVER
        /// </summary>
        SV_TYPE_TERMINALSERVER = 0x02000000,

        /// <summary>
        /// SV_TYPE_CLUSTER_VS_NT
        /// </summary>
        SV_TYPE_CLUSTER_VS_NT = 0x04000000,

        /// <summary>
        /// SV_TYPE_DCE
        /// </summary>
        SV_TYPE_DCE = 0x10000000,

        /// <summary>
        /// SV_TYPE_ALTERNATE_XPORT
        /// </summary>
        SV_TYPE_ALTERNATE_XPORT = 0x20000000,

        /// <summary>
        /// SV_TYPE_LOCAL_LIST_ONLY
        /// </summary>
        SV_TYPE_LOCAL_LIST_ONLY = 0x40000000,

        /// <summary>
        /// SV_TYPE_DOMAIN_ENUM
        /// </summary>
        SV_TYPE_DOMAIN_ENUM = 0x80000000,

        /// <summary>
        /// SV_TYPE_ALL
        /// </summary>
        SV_TYPE_ALL = 0xFFFFFFFF,
    }
}
