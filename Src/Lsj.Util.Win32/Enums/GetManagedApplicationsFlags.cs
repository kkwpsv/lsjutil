using System;
using static Lsj.Util.Win32.Advapi32;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// <see cref="GetManagedApplications"/> flags
    /// </summary>
    [Flags]
    public enum GetManagedApplicationsFlags : uint
    {
        /// <summary>
        /// MANAGED_APPS_USERAPPLICATIONS
        /// </summary>
        MANAGED_APPS_USERAPPLICATIONS = 0x1,

        /// <summary>
        /// MANAGED_APPS_FROMCATEGORY
        /// </summary>
        MANAGED_APPS_FROMCATEGORY = 0x2,
    }
}
