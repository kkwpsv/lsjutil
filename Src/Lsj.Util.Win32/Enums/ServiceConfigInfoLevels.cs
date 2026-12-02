namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// Service config info levels
    /// </summary>
    public enum ServiceConfigInfoLevels : uint
    {
        /// <summary>
        /// SERVICE_CONFIG_DESCRIPTION
        /// </summary>
        SERVICE_CONFIG_DESCRIPTION = 1,

        /// <summary>
        /// SERVICE_CONFIG_FAILURE_ACTIONS
        /// </summary>
        SERVICE_CONFIG_FAILURE_ACTIONS = 2,

        /// <summary>
        /// SERVICE_CONFIG_DELAYED_AUTO_START_INFO
        /// </summary>
        SERVICE_CONFIG_DELAYED_AUTO_START_INFO = 3,

        /// <summary>
        /// SERVICE_CONFIG_FAILURE_ACTIONS_FLAG
        /// </summary>
        SERVICE_CONFIG_FAILURE_ACTIONS_FLAG = 4,

        /// <summary>
        /// SERVICE_CONFIG_SERVICE_SID_INFO
        /// </summary>
        SERVICE_CONFIG_SERVICE_SID_INFO = 5,

        /// <summary>
        /// SERVICE_CONFIG_REQUIRED_PRIVILEGES_INFO
        /// </summary>
        SERVICE_CONFIG_REQUIRED_PRIVILEGES_INFO = 6,

        /// <summary>
        /// SERVICE_CONFIG_PRESHUTDOWN_INFO
        /// </summary>
        SERVICE_CONFIG_PRESHUTDOWN_INFO = 7,

        /// <summary>
        /// SERVICE_CONFIG_TRIGGER_INFO
        /// </summary>
        SERVICE_CONFIG_TRIGGER_INFO = 8,

        /// <summary>
        /// SERVICE_CONFIG_PREFERRED_NODE
        /// </summary>
        SERVICE_CONFIG_PREFERRED_NODE = 9,

        /// <summary>
        /// SERVICE_CONFIG_LAUNCH_PROTECTED
        /// </summary>
        SERVICE_CONFIG_LAUNCH_PROTECTED = 12,
    }
}
