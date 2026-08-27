using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Defines video processing capabilities for a Microsoft Direct3D 11 video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_device_caps"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_DEVICE_CAPS : uint
    {
        /// <summary>
        /// The video processor can blend video content in linear color space.
        /// Most video content is gamma corrected, resulting in nonlinear values.
        /// This capability flag means that the video processor converts colors to linear space before blending, which produces better results.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_DEVICE_CAPS_LINEAR_SPACE = 0x1,

        /// <summary>
        /// The video processor supports the xvYCC color space for YCbCr data.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_DEVICE_CAPS_xvYCC = 0x2,

        /// <summary>
        /// The video processor can perform range conversion when the input and output are both RGB
        /// but use different color ranges (0-255 or 16-235, for 8-bit RGB).
        /// </summary>
        D3D11_VIDEO_PROCESSOR_DEVICE_CAPS_RGB_RANGE_CONVERSION = 0x4,

        /// <summary>
        /// The video processor can apply a matrix conversion to YCbCr values when the input and output are both YCbCr.
        /// For example, the driver can convert colors from BT.601 to BT.709.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_DEVICE_CAPS_YCbCr_MATRIX_CONVERSION = 0x8,

        /// <summary>
        /// <para>
        /// The video processor supports YUV nominal range .
        /// </para>
        /// <para>
        /// Supported in Windows 8.1 and later.
        /// </para>
        /// </summary>
        D3D11_VIDEO_PROCESSOR_DEVICE_CAPS_NOMINAL_RANGE = 0x10
    }
}
