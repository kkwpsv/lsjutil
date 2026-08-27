using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Specifies how a video format can be used for video processing.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_format_support"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_FORMAT_SUPPORT : uint
    {
        /// <summary>
        /// The format can be used as the input to the video processor.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FORMAT_SUPPORT_INPUT = 0x1,

        /// <summary>
        /// The format can be used as the output from the video processor.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FORMAT_SUPPORT_OUTPUT = 0x2
    }
}
