using System.Runtime.InteropServices;

namespace Lsj.Util.Win32.DirectX.Structs
{
    /// <summary>
    /// <para>
    /// Defines the range of supported values for an image filter.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/ns-d3d11-d3d11_video_processor_filter_range"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// The multiplier enables the filter range to have a fractional step value.
    /// </para>
    /// <para>
    /// For example, a hue filter might have an actual range of [–180.0 ... +180.0] with a step size of 0.25.
    /// The device would report the following range and multiplier:
    /// </para>
    /// <para>
    /// <list type="bullet">
    /// <item>
    /// <description>
    /// Minimum: –720
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// Maximum: +720
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// Multiplier: 0.25
    /// </description>
    /// </item>
    /// </list>
    /// </para>
    /// <para>
    /// In this case, a filter value of 2 would be interpreted by the device as 0.50 (or 2 × 0.25).
    /// </para>
    /// <para>
    /// The device should use a multiplier that can be represented exactly as a base-2 fraction.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct D3D11_VIDEO_PROCESSOR_FILTER_RANGE
    {
        /// <summary>
        /// The minimum value of the filter.
        /// </summary>
        public int Minimum;

        /// <summary>
        /// The maximum value of the filter.
        /// </summary>
        public int Maximum;

        /// <summary>
        /// The default value of the filter.
        /// </summary>
        public int Default;

        /// <summary>
        /// A multiplier.
        /// Use the following formula to translate the filter setting into the actual filter value:
        /// Actual Value = Set Value × Multiplier.
        /// </summary>
        public float Multiplier;
    }
}
