using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Specifies the inverse telecine (IVTC) capabilities of a video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_itelecine_caps"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS : uint
    {
        /// <summary>
        /// The video processor can reverse 3:2 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_32 = 0x1,

        /// <summary>
        /// The video processor can reverse 2:2 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_22 = 0x2,

        /// <summary>
        /// The video processor can reverse 2:2:2:4 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_2224 = 0x4,

        /// <summary>
        /// The video processor can reverse 2:3:3:2 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_2332 = 0x8,

        /// <summary>
        /// The video processor can reverse 3:2:3:2:2 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_32322 = 0x10,

        /// <summary>
        /// The video processor can reverse 5:5 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_55 = 0x20,

        /// <summary>
        /// The video processor can reverse 6:4 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_64 = 0x40,

        /// <summary>
        /// The video processor can reverse 8:7 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_87 = 0x80,

        /// <summary>
        /// The video processor can reverse 2:2:2:2:2:2:2:2:2:2:2:3 pulldown.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_222222222223 = 0x100,

        /// <summary>
        /// The video processor can reverse other telecine modes not listed here.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_ITELECINE_CAPS_OTHER = 0x80000000
    }
}
