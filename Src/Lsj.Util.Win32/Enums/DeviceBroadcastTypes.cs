namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Device broadcast types
    /// </summary>
    public enum DeviceBroadcastTypes
    {
        /// <summary>
        /// DBT_CONFIGCHANGECANCELED
        /// </summary>
        DBT_CONFIGCHANGECANCELED = 0x0019,

        /// <summary>
        /// DBT_CONFIGCHANGED
        /// </summary>
        DBT_CONFIGCHANGED = 0x0018,

        /// <summary>
        /// DBT_CUSTOMEVENT
        /// </summary>
        DBT_CUSTOMEVENT = 0x8006,

        /// <summary>
        /// DBT_DEVICEARRIVAL
        /// </summary>
        DBT_DEVICEARRIVAL = 0x8000,

        /// <summary>
        /// DBT_DEVICEQUERYREMOVE
        /// </summary>
        DBT_DEVICEQUERYREMOVE = 0x8001,

        /// <summary>
        /// DBT_DEVICEQUERYREMOVEFAILED
        /// </summary>
        DBT_DEVICEQUERYREMOVEFAILED = 0x8002,

        /// <summary>
        /// DBT_DEVICEREMOVECOMPLETE
        /// </summary>
        DBT_DEVICEREMOVECOMPLETE = 0x8004,

        /// <summary>
        /// DBT_DEVICEREMOVEPENDING
        /// </summary>
        DBT_DEVICEREMOVEPENDING = 0x8003,

        /// <summary>
        /// DBT_DEVICETYPESPECIFIC
        /// </summary>
        DBT_DEVICETYPESPECIFIC = 0x8005,

        /// <summary>
        /// DBT_DEVNODES_CHANGED
        /// </summary>
        DBT_DEVNODES_CHANGED = 0x0007,

        /// <summary>
        /// DBT_QUERYCHANGECONFIG
        /// </summary>
        DBT_QUERYCHANGECONFIG = 0x0017,

        /// <summary>
        /// DBT_USERDEFINED
        /// </summary>
        DBT_USERDEFINED = 0xFFFF,
    }
}
