using Lsj.Util.Win32.BaseTypes;
using Lsj.Util.Win32.DirectX.ComInterfaces;
using Lsj.Util.Win32.DirectX.Enums;
using System.Runtime.InteropServices;

namespace Lsj.Util.Win32.DirectX.Structs
{
    /// <summary>
    /// <para>
    /// Describes the capabilities of a Microsoft Direct3D 11 video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ns-d3d11-d3d11_video_processor_caps"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// The video processor stores state information for each input stream. These states persist between blits.
    /// With each blit, the application selects which streams to enable or disable.
    /// Disabling a stream does not affect the state information for that stream.
    /// </para>
    /// <para>
    /// The <see cref="MaxStreamStates"/> member gives the maximum number of stream states that can be saved.
    /// The <see cref="MaxInputStreams"/> member gives the maximum number of streams that can be enabled during a blit.
    /// These two values can differ.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct D3D11_VIDEO_PROCESSOR_CAPS
    {
        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_DEVICE_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_DEVICE_CAPS DeviceCaps;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_FEATURE_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_FEATURE_CAPS FeatureCaps;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSPR_FILTER_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSPR_FILTER_CAPS FilterCaps;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_FORMAT_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_FORMAT_CAPS InputFormatCaps;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS AutoStreamCaps;

        /// <summary>
        /// A bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_STEREO_CAPS"/> enumeration.
        /// </summary>
        public D3D11_VIDEO_PROCESSOR_STEREO_CAPS StereoCaps;

        /// <summary>
        /// The number of frame-rate conversion capabilities.
        /// To enumerate the frame-rate conversion capabilities,
        /// call the <see cref="ID3D11VideoProcessorEnumerator.GetVideoProcessorRateConversionCaps"/> method.
        /// </summary>
        public UINT RateConversionCapsCount;

        /// <summary>
        /// The maximum number of input streams that can be enabled at the same time.
        /// </summary>
        public UINT MaxInputStreams;

        /// <summary>
        /// The maximum number of input streams for which the device can store state data.
        /// </summary>
        public UINT MaxStreamStates;
    }
}
