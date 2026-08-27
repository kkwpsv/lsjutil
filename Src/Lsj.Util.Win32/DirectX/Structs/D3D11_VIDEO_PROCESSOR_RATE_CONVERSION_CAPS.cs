using Lsj.Util.Win32.BaseTypes;
using Lsj.Util.Win32.DirectX.ComInterfaces;
using Lsj.Util.Win32.DirectX.Enums;
using System.Runtime.InteropServices;

namespace Lsj.Util.Win32.DirectX.Structs
{
    /// <summary>
    /// <para>
    /// Defines a group of video processor capabilities that are associated with frame-rate conversion, including deinterlacing and inverse telecine.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ns-d3d11-d3d11_video_processor_rate_conversion_caps"/>
    /// </para>
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS
    {
        /// <summary>
        /// The number of past reference frames required to perform the optimal video processing.
        /// </summary>
        public UINT PastFrames;

        /// <summary>
        /// The number of future reference frames required to perform the optimal video processing.
        /// </summary>
        public UINT FutureFrames;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS ProcessorCaps;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS ITelecineCaps;

        /// The number of custom frame rates that the driver supports. To get the list of custom frame rates,
        /// call the <see cref="ID3D11VideoProcessorEnumerator.GetVideoProcessorCustomRate"/> method.
        public UINT CustomRateCount;
    }
}
