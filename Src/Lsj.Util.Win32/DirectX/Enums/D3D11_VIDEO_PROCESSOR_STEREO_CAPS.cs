using System;
using static Lsj.Util.Win32.DirectX.Enums.D3D11_VIDEO_PROCESSOR_STEREO_FORMAT;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Defines stereo 3D capabilities for a Microsoft Direct3D 11 video processor.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_stereo_caps"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_STEREO_CAPS : uint
    {
        /// <summary>
        /// The video processor supports the <see cref="D3D11_VIDEO_PROCESSOR_STEREO_FORMAT_MONO_OFFSET"/> format.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_STEREO_CAPS_MONO_OFFSET = 0x1,

        /// <summary>
        /// The video processor supports the <see cref="D3D11_VIDEO_PROCESSOR_STEREO_FORMAT_ROW_INTERLEAVED"/> format.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_STEREO_CAPS_ROW_INTERLEAVED = 0x2,

        /// <summary>
        /// The video processor supports the <see cref="D3D11_VIDEO_PROCESSOR_STEREO_FORMAT_COLUMN_INTERLEAVED"/> format.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_STEREO_CAPS_COLUMN_INTERLEAVED = 0x4,

        /// <summary>
        /// The video processor supports the <see cref="D3D11_VIDEO_PROCESSOR_STEREO_FORMAT_CHECKERBOARD"/> format.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_STEREO_CAPS_CHECKERBOARD = 0x8,

        /// <summary>
        /// The video processor can flip one or both views.
        /// For more information, see <see cref="D3D11_VIDEO_PROCESSOR_STEREO_FLIP_MODE"/>.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_STEREO_CAPS_FLIP_MODE = 0x10
    }
}
