using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Specifies the automatic image processing capabilities of the video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_auto_stream_caps"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS : uint
    {
        /// <summary>
        /// Denoise.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_DENOISE = 0x1,

        /// <summary>
        /// Deringing.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_DERINGING = 0x2,

        /// <summary>
        /// Edge enhancement.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_EDGE_ENHANCEMENT = 0x4,

        /// <summary>
        /// Color correction.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_COLOR_CORRECTION = 0x8,

        /// <summary>
        /// Flesh-tone mapping.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_FLESH_TONE_MAPPING = 0x10,

        /// <summary>
        /// Image stabilization.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_IMAGE_STABILIZATION = 0x20,

        /// <summary>
        /// Enhanced image resolution.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_SUPER_RESOLUTION = 0x40,

        /// <summary>
        /// Anamorphic scaling.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_AUTO_STREAM_CAPS_ANAMORPHIC_SCALING = 0x80
    }
}
