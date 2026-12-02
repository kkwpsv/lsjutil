using System;
using static Lsj.Util.Win32.Advapi32;
using static Lsj.Util.Win32.Enums.StandardAccessRights;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// <para>
    /// Service Control Manager Access Rights
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/services/service-security-and-access-rights"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum ServiceControlManagerAccessRights : uint
    {
        /// <summary>
        /// Includes <see cref="STANDARD_RIGHTS_REQUIRED"/>, in addition to all access rights in this table.
        /// </summary>
        SC_MANAGER_ALL_ACCESS = 0xF003F,

        /// <summary>
        /// Required to call the <see cref="CreateService"/> function to create a service object and add it to the database.
        /// </summary>
        SC_MANAGER_CREATE_SERVICE = 0x0002,

        /// <summary>
        /// Required to connect to the service control manager.
        /// </summary>
        SC_MANAGER_CONNECT = 0x0001,

        /// <summary>
        /// <para>
        /// Required to call the <see cref="EnumServicesStatus"/> or <see cref="EnumServicesStatusEx"/> function to list the services that are in the database.
        /// </para>
        /// <para>
        /// Required to call the <see cref="NotifyServiceStatusChange"/> function to receive notification when any service is created or deleted.
        /// </para>
        /// </summary>
        SC_MANAGER_ENUMERATE_SERVICE = 0x0004,

        /// <summary>
        /// Required to call the <see cref="LockServiceDatabase"/> function to acquire a lock on the database.
        /// </summary>
        SC_MANAGER_LOCK = 0x0008,

        /// <summary>
        /// Required to call the <see cref="NotifyBootConfigStatus"/> function.
        /// </summary>
        SC_MANAGER_MODIFY_BOOT_CONFIG = 0x0020,

        /// <summary>
        /// Required to call the <see cref="QueryServiceLockStatus"/> function to retrieve the lock status information for the database.
        /// </summary>
        SC_MANAGER_QUERY_LOCK_STATUS = 0x0010,
    }
}
