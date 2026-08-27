using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Defines capabilities related to input formats for a Microsoft Direct3D 11 video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_format_caps"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// These flags define video processing capabilities that usually are not needed, and that video devices are therefore not required to support.
    /// </para>
    /// <para>
    /// The first three flags relate to RGB support for functions that are normally applied to YCbCr video:
    /// deinterlacing, color adjustment, and luma keying.
    /// A device that supports these functions for YCbCr is not required to support them for RGB input.
    /// Supporting RGB input for these functions is an additional capability, reflected by these constants.
    /// Note that the driver might convert the input to another color space, perform the indicated function, and then convert the result back to RGB.
    /// </para>
    /// <para>
    /// Similarly, a device that supports deinterlacing is not required to support deinterlacing of palettized formats.
    /// This capability is indicated by the <see cref="D3D11_VIDEO_PROCESSOR_FORMAT_CAPS_PALETTE_INTERLACED"/> flag.
    /// </para>
    /// </remarks>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_FORMAT_CAPS : uint
    {
        /// <summary>
        /// The video processor can deinterlace an input stream that contains interlaced RGB video.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FORMAT_CAPS_RGB_INTERLACED = 0x1,

        /// <summary>
        /// The video processor can perform color adjustment on RGB video.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FORMAT_CAPS_RGB_PROCAMP = 0x2,

        /// <summary>
        /// The video processor can perform luma keying on RGB video.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FORMAT_CAPS_RGB_LUMA_KEY = 0x4,

        /// <summary>
        /// The video processor can deinterlace input streams with palettized color formats.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_FORMAT_CAPS_PALETTE_INTERLACED = 0x8
    }
}
