using Lsj.Util.Win32.Attributes;
using Lsj.Util.Win32.BaseTypes;
using Lsj.Util.Win32.ComInterfaces;
using Lsj.Util.Win32.DirectX.Enums;
using Lsj.Util.Win32.DirectX.Structs;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.BaseTypes.HRESULT;

namespace Lsj.Util.Win32.DirectX.ComInterfaces
{
    /// <summary>
    /// <para>
    /// Enumerates the video processor capabilities of a Microsoft Direct3D 11 device.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/nn-d3d11-id3d11videoprocessorenumerator"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// To get a pointer to this interface, call <see cref="ID3D11VideoDevice.CreateVideoProcessorEnumerator"/>.
    /// </para>
    /// <para>
    /// To create an instance of the video processor,
    /// pass the <see cref="ID3D11VideoProcessorEnumerator"/> pointer to the <see cref="ID3D11VideoDevice.CreateVideoProcessor"/> method.
    /// </para>
    /// </remarks>
    [WindowsVersionRequirement(WindowsVersion.Windows8)]
    [ComInterface(IID = "31627037-53AB-4200-9061-05FAA9AB45F9", BeginVTableSlotIndex = 7, EndVTableSlotIndex = 12,
        InheritedFromTypes = [typeof(IUnknown), typeof(ID3D11DeviceChild)])]
    public unsafe struct ID3D11VideoProcessorEnumerator
    {
        nint* _vTable;

        /// <summary>
        /// Gets the content description that was used to create this enumerator.
        /// </summary>
        /// <param name="pContentDesc">
        /// A pointer to a <see cref="D3D11_VIDEO_PROCESSOR_CONTENT_DESC"/> structure that receives the content description.
        /// </param>
        /// <returns>
        /// If this method succeeds, it returns <see cref="S_OK"/>.
        /// Otherwise, it returns an <see cref="HRESULT"/> error code.
        /// </returns>
        public HRESULT GetVideoProcessorContentDesc([Out] out D3D11_VIDEO_PROCESSOR_CONTENT_DESC pContentDesc)
        {
            fixed (void* thisPtr = &this)
            {
                return ((delegate* unmanaged[Stdcall]<void*, out D3D11_VIDEO_PROCESSOR_CONTENT_DESC, HRESULT>)_vTable[7])(thisPtr, out pContentDesc);
            }
        }

        /// <summary>
        /// <para>
        /// Queries whether the video processor supports a specified video format.
        /// </para>
        /// <para>
        /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/d3d11/nf-d3d11-id3d11videoprocessorenumerator-checkvideoprocessorformat"/>
        /// </para>
        /// </summary>
        /// <param name="Format">
        /// The video format to query, specified as a <see cref="DXGI_FORMAT"/> value.
        /// </param>
        /// <param name="pFlags">
        /// Receives a bitwise OR of zero or more flags from the <see cref="D3D11_VIDEO_PROCESSOR_FORMAT_SUPPORT"/> enumeration.
        /// </param>
        /// <returns>
        /// If this method succeeds, it returns <see cref="S_OK"/>.
        /// Otherwise, it returns an <see cref="HRESULT"/> error code.
        /// </returns>
        public HRESULT CheckVideoProcessorFormat([In] DXGI_FORMAT Format, [Out] out D3D11_VIDEO_PROCESSOR_FORMAT_SUPPORT pFlags)
        {
            fixed (void* thisPtr = &this)
            {
                return ((delegate* unmanaged[Stdcall]<void*, DXGI_FORMAT, out D3D11_VIDEO_PROCESSOR_FORMAT_SUPPORT, HRESULT>)_vTable[8])
                    (thisPtr, Format, out pFlags);
            }
        }

        /// <summary>
        /// Gets the capabilities of the video processor.
        /// </summary>
        /// <param name="pCaps">
        /// A pointer to a <see cref="D3D11_VIDEO_PROCESSOR_CAPS"/> structure that receives the capabilities.
        /// </param>
        /// <returns>
        /// If this method succeeds, it returns <see cref="S_OK"/>.
        /// Otherwise, it returns an <see cref="HRESULT"/> error code.
        /// </returns>
        public HRESULT GetVideoProcessorCaps([Out] out D3D11_VIDEO_PROCESSOR_CAPS pCaps)
        {
            fixed (void* thisPtr = &this)
            {
                return ((delegate* unmanaged[Stdcall]<void*, out D3D11_VIDEO_PROCESSOR_CAPS, HRESULT>)_vTable[9])(thisPtr, out pCaps);
            }
        }

        /// <summary>
        /// Returns a group of video processor capabilities that are associated with frame-rate conversion, including deinterlacing and inverse telecine.
        /// </summary>
        /// <param name="TypeIndex">
        /// The zero-based index of the group to retrieve.
        /// To get the maximum index, call <see cref="GetVideoProcessorCaps"/>
        /// and check the <see cref="D3D11_VIDEO_PROCESSOR_CAPS.RateConversionCapsCount"/> member of the <see cref="D3D11_VIDEO_PROCESSOR_CAPS"/> structure.
        /// </param>
        /// <param name="pCaps">
        /// A pointer to a <see cref="D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS"/> structure that receives the frame-rate conversion capabilities.
        /// </param>
        /// <returns>
        /// If this method succeeds, it returns <see cref="S_OK"/>.
        /// Otherwise, it returns an <see cref="HRESULT"/> error code.
        /// </returns>
        /// <remarks>
        /// The capabilities defined in the <see cref="D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS"/> structure are interdependent.
        /// Therefore, the driver can support multiple, distinct groups of these capabilities.
        /// </remarks>
        public HRESULT GetVideoProcessorRateConversionCaps([In] UINT TypeIndex, [Out] out D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS pCaps)
        {
            fixed (void* thisPtr = &this)
            {
                return ((delegate* unmanaged[Stdcall]<void*, UINT, out D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS, HRESULT>)_vTable[10])(thisPtr, TypeIndex, out pCaps);
            }
        }

        /// <summary>
        /// Gets a list of custom frame rates that a video processor supports.
        /// </summary>
        /// <param name="TypeIndex">
        /// The zero-based index of the frame-rate capability group.
        /// To get the maxmum index, call <see cref="GetVideoProcessorCaps"/>
        /// and check the <see cref="D3D11_VIDEO_PROCESSOR_CAPS.RateConversionCapsCount"/> member of the <see cref="D3D11_VIDEO_PROCESSOR_CAPS"/> structure.
        /// </param>
        /// <param name="CustomRateIndex">
        /// <para>
        /// The zero-based index of the custom rate to retrieve.
        /// To get the maximum index, call <see cref="GetVideoProcessorRateConversionCaps"/>
        /// and check the <see cref="D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS.CustomRateCount"/> member
        /// of the <see cref="D3D11_VIDEO_PROCESSOR_RATE_CONVERSION_CAPS"/> structure.
        /// </para>
        /// <para>
        /// This index value is always relative to the capability group specified in the <paramref name="TypeIndex"/> parameter.
        /// </para>
        /// </param>
        /// <param name="pRate">
        /// A pointer to a <see cref="D3D11_VIDEO_PROCESSOR_CUSTOM_RATE"/> structure that receives the custom rate.
        /// </param>
        /// <returns>
        /// If this method succeeds, it returns <see cref="S_OK"/>.
        /// Otherwise, it returns an <see cref="HRESULT"/> error code.
        /// </returns>
        public HRESULT GetVideoProcessorCustomRate([In] UINT TypeIndex, [In] UINT CustomRateIndex, [Out] out D3D11_VIDEO_PROCESSOR_CUSTOM_RATE pRate)
        {
            fixed (void* thisPtr = &this)
            {
                return ((delegate* unmanaged[Stdcall]<void*, UINT, UINT, out D3D11_VIDEO_PROCESSOR_CUSTOM_RATE, HRESULT>)_vTable[11])
                    (thisPtr, TypeIndex, CustomRateIndex, out pRate);
            }
        }

        /// <summary>
        /// Gets the range of values for an image filter.
        /// </summary>
        /// <param name="Filter">
        /// The type of image filter, specified as a <see cref="D3D11_VIDEO_PROCESSOR_FILTER"/> value.
        /// </param>
        /// <param name="pRange">
        /// A pointer to a <see cref="D3D11_VIDEO_PROCESSOR_FILTER_RANGE"/> structure.
        /// The method fills the structure with the range of values for the specified filter.
        /// </param>
        /// <returns>
        /// If this method succeeds, it returns <see cref="S_OK"/>.
        /// Otherwise, it returns an <see cref="HRESULT"/> error code.
        /// </returns>
        public HRESULT GetVideoProcessorFilterRange([In] D3D11_VIDEO_PROCESSOR_FILTER Filter, [Out] out D3D11_VIDEO_PROCESSOR_FILTER_RANGE pRange)
        {
            fixed (void* thisPtr = &this)
            {
                return ((delegate* unmanaged[Stdcall]<void*, D3D11_VIDEO_PROCESSOR_FILTER, out D3D11_VIDEO_PROCESSOR_FILTER_RANGE, HRESULT>)_vTable[12])(thisPtr, Filter, out pRange);
            }
        }
    }
}
