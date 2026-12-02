using System;
using static Lsj.Util.Win32.Advapi32;

namespace Lsj.Util.Win32.Enums
{
    /// <summary>
    /// <see cref="IsTextUnicode"/> results
    /// </summary>
    [Flags]
    public enum IsTextUnicodeResults
    {
        /// <summary>
        /// IS_TEXT_UNICODE_ASCII16
        /// </summary>
        IS_TEXT_UNICODE_ASCII16 = 0x0001,

        /// <summary>
        /// IS_TEXT_UNICODE_REVERSE_ASCII16
        /// </summary>
        IS_TEXT_UNICODE_REVERSE_ASCII16 = 0x0010,

        /// <summary>
        /// IS_TEXT_UNICODE_STATISTICS
        /// </summary>
        IS_TEXT_UNICODE_STATISTICS = 0x0002,

        /// <summary>
        /// IS_TEXT_UNICODE_REVERSE_STATISTICS
        /// </summary>
        IS_TEXT_UNICODE_REVERSE_STATISTICS = 0x0020,

        /// <summary>
        /// IS_TEXT_UNICODE_CONTROLS
        /// </summary>
        IS_TEXT_UNICODE_CONTROLS = 0x0004,

        /// <summary>
        /// IS_TEXT_UNICODE_REVERSE_CONTROLS
        /// </summary>
        IS_TEXT_UNICODE_REVERSE_CONTROLS = 0x0040,

        /// <summary>
        /// IS_TEXT_UNICODE_SIGNATURE
        /// </summary>
        IS_TEXT_UNICODE_SIGNATURE = 0x0008,

        /// <summary>
        /// IS_TEXT_UNICODE_REVERSE_SIGNATURE
        /// </summary>
        IS_TEXT_UNICODE_REVERSE_SIGNATURE = 0x0080,

        /// <summary>
        /// IS_TEXT_UNICODE_ILLEGAL_CHARS
        /// </summary>
        IS_TEXT_UNICODE_ILLEGAL_CHARS = 0x0100,

        /// <summary>
        /// IS_TEXT_UNICODE_ODD_LENGTH
        /// </summary>
        IS_TEXT_UNICODE_ODD_LENGTH = 0x0200,

        /// <summary>
        /// IS_TEXT_UNICODE_NULL_BYTES
        /// </summary>
        IS_TEXT_UNICODE_NULL_BYTES = 0x1000,

        /// <summary>
        /// IS_TEXT_UNICODE_UNICODE_MASK
        /// </summary>
        IS_TEXT_UNICODE_UNICODE_MASK = 0x000F,

        /// <summary>
        /// IS_TEXT_UNICODE_REVERSE_MASK
        /// </summary>
        IS_TEXT_UNICODE_REVERSE_MASK = 0x00F0,

        /// <summary>
        /// IS_TEXT_UNICODE_NOT_UNICODE_MASK
        /// </summary>
        IS_TEXT_UNICODE_NOT_UNICODE_MASK = 0x0F00,

        /// <summary>
        /// IS_TEXT_UNICODE_NOT_ASCII_MASK
        /// </summary>
        IS_TEXT_UNICODE_NOT_ASCII_MASK = 0xF000,
    }
}
