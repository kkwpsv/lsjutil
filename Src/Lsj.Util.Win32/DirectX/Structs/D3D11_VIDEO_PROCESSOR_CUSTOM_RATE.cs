using Lsj.Util.Win32.BaseTypes;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.BaseTypes.BOOL;

namespace Lsj.Util.Win32.DirectX.Structs
{
    /// <summary>
    /// <para>
    /// Specifies a custom rate for frame-rate conversion or inverse telecine (IVTC).
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ns-d3d11-d3d11_video_processor_custom_rate"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// The <see cref="CustomRate"/> member gives the rate conversion factor,
    /// while the remaining members define the pattern of input and output samples.
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct D3D11_VIDEO_PROCESSOR_CUSTOM_RATE
    {
        /// <summary>
        /// The ratio of the output frame rate to the input frame rate,
        /// expressed as a <see cref="DXGI_RATIONAL"/> structure that holds a rational number.
        /// </summary>
        public DXGI_RATIONAL CustomRate;

        /// <summary>
        /// The number of output frames that will be generated for every <c>N</c> input samples,
        /// where <c>N</c> = <see cref="InputFramesOrFields"/>.
        /// </summary>
        public UINT OutputFrames;

        /// <summary>
        /// If <see cref="TRUE"/>, the input stream must be interlaced.
        /// Otherwise, the input stream must be progressive.
        /// </summary>
        public BOOL InputInterlaced;

        /// <summary>
        /// The number of input fields or frames for every <c>N</c> output frames that will be generated, 
        /// where <c>N</c> = <see cref="OutputFrames"/>.
        /// </summary>
        public UINT InputFramesOrFields;
    }
}
