using Lsj.Util.Win32.BaseTypes;
using Lsj.Util.Win32.Enums;
using System.Runtime.InteropServices;
using static Lsj.Util.Win32.Advapi32;
using static Lsj.Util.Win32.Constants;
using static Lsj.Util.Win32.Enums.EventTypes;
using static Lsj.Util.Win32.Enums.ReadEventLogFlags;
using static Lsj.Util.Win32.Kernel32;

namespace Lsj.Util.Win32.Structs
{
    /// <summary>
    /// <para>
    /// Contains information about an event record returned by the <see cref="ReadEventLog"/> function.
    /// </para>
    /// <para>
    /// From: <see href="https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-eventlogrecord"/>
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// The defined members are followed by the replacement strings for the message identified by the event identifier,
    /// the binary information, some pad bytes to make sure the full entry is on a <see cref="DWORD"/> boundary,
    /// and finally the length of the log entry again.
    /// Because the strings and the binary information can be of any length, no structure members are defined to reference them.
    /// The declaration of this structure in Winnt.h describes these members as follows:
    /// </para>
    /// <code>
    ///     // WCHAR SourceName[]
    ///     // WCHAR Computername[]
    ///     // SID   UserSid
    ///     // WCHAR Strings[]
    ///     // BYTE  Data[]
    ///     // CHAR  Pad[]
    ///     // DWORD Length;
    /// </code>
    /// <para>
    /// The source name is a variable-length string that specifies the name of the event source.
    /// The computer name is the name of the computer that generated the event.
    /// It may be followed with some padding bytes so that the user SID is aligned on a <see cref="DWORD"/> boundary.
    /// The user SID identifies the active user at the time this event was logged.
    /// If <see cref="UserSidLength"/> is zero, this field may be empty.
    /// </para>
    /// <para>
    /// The event identifier together with source name and a language identifier identify a string that describes the event in more detail.
    /// The strings are used as replacement strings and are merged into the message string to make a complete message.
    /// The message strings are contained in a message file specified in the source entry in the registry.
    /// To obtain the appropriate message string from the message file,
    /// load the message file with the <see cref="LoadLibrary"/> function and use the <see cref="FormatMessage"/> function.
    /// </para>
    /// <para>
    /// The binary information is information that is specific to the event.
    /// It could be the contents of the processor registers when a device driver got an error,
    /// a dump of an invalid packet that was received from the network,
    /// a dump of all the structures in a program (when the data area was detected to be corrupt), and so on.
    /// This information should be useful to the writer of the device driver or the application
    /// in tracking down bugs or unauthorized breaks into the application.
    /// </para>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct EVENTLOGRECORD
    {
        /// <summary>
        /// The size of this event record, in bytes.
        /// Note that this value is stored at both ends of the entry to ease moving forward or backward through the log.
        /// The length includes any pad bytes inserted at the end of the record for <see cref="DWORD"/> alignment.
        /// </summary>
        public DWORD Length;

        /// <summary>
        /// A DWORD value that is always set to <see cref="ELF_LOG_SIGNATURE"/> (the value is 0x654c664c), which is ASCII for eLfL.
        /// </summary>
        public DWORD Reserved;

        /// <summary>
        /// The number of the record.
        /// This value can be used with the <see cref="EVENTLOG_SEEK_READ"/> flag in the <see cref="ReadEventLog"/> function
        /// to begin reading at a specified record. For more information, see Event Log Records.
        /// </summary>
        public DWORD RecordNumber;

        /// <summary>
        /// The time at which this entry was submitted.
        /// This time is measured in the number of seconds elapsed since 00:00:00 January 1, 1970, Universal Coordinated Time.
        /// </summary>
        public DWORD TimeGenerated;

        /// <summary>
        /// The time at which this entry was received by the service to be written to the log.
        /// This time is measured in the number of seconds elapsed since 00:00:00 January 1, 1970, Universal Coordinated Time.
        /// </summary>
        public DWORD TimeWritten;

        /// <summary>
        /// The event identifier.
        /// The value is specific to the event source for the event,
        /// and is used with source name to locate a description string in the message file for the event source.
        /// For more information, see Event Identifiers.
        /// </summary>
        public DWORD EventID;

        /// <summary>
        /// <para>
        /// The type of event. This member can be one of the following values.
        /// </para>
        /// <para>
        /// <list type="table">
        /// <listheader>
        /// <term>
        /// Value
        /// </term>
        /// <term>
        /// Meaning
        /// </term>
        /// </listheader>
        /// <item>
        /// <term>
        /// <para>
        /// <see cref="EVENTLOG_ERROR_TYPE"/>
        /// </para>
        /// <para>
        /// 0x0001
        /// </para>
        /// </term>
        /// <term>
        /// Error event
        /// </term>
        /// </item>
        /// <item>
        /// <term>
        /// <para>
        /// <see cref="EVENTLOG_AUDIT_FAILURE"/>
        /// </para>
        /// <para>
        /// 0x0010
        /// </para>
        /// </term>
        /// <term>
        /// Failure Audit event
        /// </term>
        /// </item>
        /// <item>
        /// <term>
        /// <para>
        /// <see cref="EVENTLOG_AUDIT_SUCCESS"/>
        /// </para>
        /// <para>
        /// 0x0008
        /// </para>
        /// </term>
        /// <term>
        /// Success Audit event
        /// </term>
        /// </item>
        /// <item>
        /// <term>
        /// <para>
        /// <see cref="EVENTLOG_INFORMATION_TYPE"/>
        /// </para>
        /// <para>
        /// 0x0004
        /// </para>
        /// </term>
        /// <term>
        /// Information event
        /// </term>
        /// </item>
        /// <item>
        /// <term>
        /// <para>
        /// <see cref="EVENTLOG_WARNING_TYPE"/>
        /// </para>
        /// <para>
        /// 0x0002
        /// </para>
        /// </term>
        /// <term>
        /// Warning event
        /// </term>
        /// </item>
        /// </list>
        /// </para>
        /// <para>
        /// For more information, see Event Types.
        /// </para>
        /// </summary>
        public EventTypes EventType;

        /// <summary>
        /// The number of strings present in the log (at the position indicated by <see cref="StringOffset"/>).
        /// These strings are merged into the message before it is displayed to the user.
        /// </summary>
        public WORD NumStrings;

        /// <summary>
        /// The category for this event.
        /// The meaning of this value depends on the event source.
        /// For more information, see Event Categories.
        /// </summary>
        public WORD EventCategory;

        /// <summary>
        /// Reserved.
        /// </summary>
        public WORD ReservedFlags;

        /// <summary>
        /// Reserved.
        /// </summary>
        public DWORD ClosingRecordNumber;

        /// <summary>
        /// The offset of the description strings within this event log record.
        /// </summary>
        public DWORD StringOffset;

        /// <summary>
        /// The size of the <c>UserSid</c> member, in bytes.
        /// This value can be zero if no security identifier was provided.
        /// </summary>
        public DWORD UserSidLength;

        /// <summary>
        /// The offset of the security identifier (SID) within this event log record.
        /// To obtain the user name for this SID, use the <see cref="LookupAccountSid"/> function.
        /// </summary>
        public DWORD UserSidOffset;

        /// <summary>
        /// The size of the event-specific data (at the position indicated by <see cref="DataOffset"/>), in bytes.
        /// </summary>
        public DWORD DataLength;

        /// <summary>
        /// The offset of the event-specific information within this event log record, in bytes.
        /// This information could be something specific (a disk driver might log the number of retries, for example),
        /// followed by binary information specific to the event being logged and to the source that generated the entry.
        /// </summary>
        public DWORD DataOffset;
    }
}
