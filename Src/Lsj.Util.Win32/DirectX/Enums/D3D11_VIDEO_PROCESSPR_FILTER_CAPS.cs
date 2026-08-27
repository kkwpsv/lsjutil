using Lsj.Util.Win32.DirectX.ComInterfaces;
using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Defines image filter capabilities for a Microsoft Direct3D 11 video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_filter_caps"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// These capability flags indicate support for the image filters defined by the <see cref="D3D11_VIDEO_PROCESSOR_FILTER"/> enumeration.
    /// To apply a particular filter, call the <see cref="ID3D11VideoContext.VideoProcessorSetStreamFilter"/> method.
    /// </remarks>
    [Flags]
    public enum D3D11_VIDEO_PROCESSPR_FILTER_CAPS : uint
    {
        /// <summary>
        /// The video processor can adjust the brightness level.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_BRIGHTNESS = 0x1,

        /// <summary>
        /// The video processor can adjust the contrast level.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_CONTRAST = 0x2,

        /// <summary>
        /// The video processor can adjust hue.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_HUE = 0x4,

        /// <summary>
        /// The video processor can adjust the saturation level.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_SATURATION = 0x8,

        /// <summary>
        /// The video processor can perform noise reduction.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_NOISE_REDUCTION = 0x10,

        /// <summary>
        /// The video processor can perform edge enhancement.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_EDGE_ENHANCEMENT = 0x20,

        /// <summary>
        /// The video processor can perform anamorphic scaling.
        /// Anamorphic scaling can be used to stretch 4:3 content to a widescreen 16:9 aspect ratio.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_ANAMORPHIC_SCALING = 0x40,

        /// <summary>
        /// For stereo 3D video, the video processor can adjust the offset between the left and right views, allowing the user to reduce potential eye strain.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FILTER_CAPS_STEREO_ADJUSTMENT = 0x80
    }
}
