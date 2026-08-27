using Lsj.Util.Win32.Attributes;
using Lsj.Util.Win32.ComInterfaces;
using System;

namespace Lsj.Util.Win32.DirectX.ComInterfaces
{
    /// <summary>
    /// <para>
    /// A device-child interface accesses data used by a device.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/nn-d3d11-id3d11devicechild"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// There are several types of device child interfaces, all of which inherit this interface.
    /// They include shaders, state objects, and input layouts.
    /// </para>
    /// <para>
    /// Windows Phone 8: This API is supported.
    /// </para>
    /// </remarks>
    [WindowsVersionRequirement(WindowsVersion.Windows7)]
    [ComInterface(IID = "1841e5c8-16b0-489b-bcc8-44cfb0d5deae", BeginVTableSlotIndex = 3, EndVTableSlotIndex = 6, InheritedFromTypes = [typeof(IUnknown)])]
    public unsafe struct ID3D11DeviceChild
    {
        nint* _vTable;
    }
}
