using Lsj.Util.Win32.DirectX.Structs;
using System;

namespace Lsj.Util.Win32.DirectX.Enums
{
    /// <summary>
    /// <para>
    /// Specifies video processing capabilities that relate to deinterlacing, inverse telecine (IVTC), and frame-rate conversion.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ne-d3d11-d3d11_video_processor_processor_caps"/>
    /// </para>
    /// </summary>
    [Flags]
    public enum D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS : uint
    {
        /// <summary>
        /// <para>
        /// The video processor can perform blend deinterlacing.
        /// </para>
        /// <para>
        /// In blend deinterlacing, the two fields from an interlaced frame are blended into a single progressive frame.
        /// A video processor uses blend deinterlacing when it deinterlaces at half rate, as when converting 60i to 30p.
        /// Blend deinterlacing does not require reference frames.
        /// </para>
        /// </summary>
        D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS_DEINTERLACE_BLEND = 0x1,

        /// <summary>
        /// <para>
        /// The video processor can perform bob deinterlacing.
        /// </para>
        /// <para>
        /// In bob deinterlacing, missing field lines are interpolated from the lines above and below.
        /// Bob deinterlacing does not require reference frames.
        /// </para>
        /// </summary>
        D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS_DEINTERLACE_BOB = 0x2,

        /// <summary>
        /// <para>
        /// The video processor can perform adaptive deinterlacing.
        /// </para>
        /// <para>
        /// Adaptive deinterlacing uses spatial or temporal interpolation,
        /// and switches between the two on a field-by-field basis, depending on the amount of motion.
        /// If the video processor does not receive enough reference frames to perform adaptive deinterlacing,
        /// it falls back to bob deinterlacing.
        /// </para>
        /// </summary>
        D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS_DEINTERLACE_ADAPTIVE = 0x4,

        /// <summary>
        /// <para>
        /// The video processor can perform motion-compensated deinterlacing.
        /// </para>
        /// <para>
        /// Motion-compensated deinterlacing uses motion vectors to recreate missing lines.
        /// If the video processor does not receive enough reference frames to perform motion-compensated deinterlacing,
        /// it falls back to bob deinterlacing.
        /// </para>
        /// </summary>
        D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS_DEINTERLACE_MOTION_COMPENSATION = 0x8,

        /// <summary>
        /// <para>
        /// The video processor can perform inverse telecine (IVTC).
        /// </para>
        /// <para>
        /// If the video processor supports this capability,
        /// the <see cref="D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS.ITelecineCaps"/> member
        /// of the <see cref="D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS"/> structure specifies which IVTC modes are supported.
        /// </para>
        /// </summary>
        D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS_INVERSE_TELECINE = 0x10,

        /// <summary>
        /// The video processor can convert the frame rate by interpolating frames.
        /// </summary>
        D3D11_VIDEO_PROCESSOR_PROCESSOR_CAPS_FRAME_RATE_CONVERSION = 0x20
    }
}
