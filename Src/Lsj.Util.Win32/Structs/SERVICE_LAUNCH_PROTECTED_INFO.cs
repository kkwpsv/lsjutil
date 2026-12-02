using Lsj.Util.Win32.Enums;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.Advapi32;
using static Lsj.Util.Win32.Enums.ServiceLaunchProtectedTypes;

namespace Lsj.Util.Win32.Structs
{
    /// <summary>
    /// <para>
    /// Indicates a service protection type.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/winsvc/ns-winsvc-service_launch_protected_info"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// This structure is used by the <see cref="ChangeServiceConfig2"/> function to specify the protection type of the service,
    /// and it is used with <see cref="QueryServiceConfig2"/> to retrieve service configuration information for protected services.
    /// In order to apply any protection type to a service, the service must be signed with an appropriate certificate.
    /// </para>
    /// <para>
    /// The <see cref="SERVICE_LAUNCH_PROTECTED_WINDOWS"/> and <see cref="SERVICE_LAUNCH_PROTECTED_WINDOWS_LIGHT"/> protection types
    /// are reserved for internal Windows use only.
    /// </para>
    /// <para>
    /// The <see cref="SERVICE_LAUNCH_PROTECTED_ANTIMALWARE_LIGHT"/> protection type
    /// can be used by the anti-malware vendors to launch their anti-malware service as protected.
    /// See Protecting Anti-Malware Services for more info.
    /// </para>
    /// <para>
    /// Once the service is launched as protected, other unprotected processes will not be able to call the following APIs on the protected service.
    /// </para>
    /// <para>
    /// <list type="bullet">
    /// <item>
    /// <description>
    /// <see cref="ChangeServiceConfig"/>
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// <see cref="ChangeServiceConfig2"/>
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// <see cref="ControlService"/>
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// <see cref="ControlServiceEx"/>
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// <see cref="DeleteService"/>
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// <see cref="SetServiceObjectSecurity"/>
    /// </description>
    /// </item>
    /// </list>
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct SERVICE_LAUNCH_PROTECTED_INFO
    {
        /// <summary>
        /// <para>
        /// The protection type of the service. This member can be one of the following values:
        /// </para>
        /// <para>
        /// <see cref="SERVICE_LAUNCH_PROTECTED_NONE"/> (0)
        /// </para>
        /// <para>
        /// <see cref="SERVICE_LAUNCH_PROTECTED_WINDOWS"/> (1)
        /// </para>
        /// <para>
        /// <see cref="SERVICE_LAUNCH_PROTECTED_WINDOWS_LIGHT"/> (2)
        /// </para>
        /// <para>
        /// <see cref="SERVICE_LAUNCH_PROTECTED_ANTIMALWARE_LIGHT"/> (3)
        /// </para>
        /// </summary>
        public ServiceLaunchProtectedTypes dwLaunchProtected;
    }
}
