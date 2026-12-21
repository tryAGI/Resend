
#nullable enable

namespace Resend
{
    /// <summary>
    /// The status of the automation. Setting `enabled` on a `disabled` or `draining` automation checks and publishes its latest workflow, including any unpublished draft, then turns it on. Setting `enabled` on an automation that is already `enabled` with a published workflow changes nothing, and an unpublished draft stays unpublished.
    /// </summary>
    public enum PatchAutomationRequestStatus
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchAutomationRequestStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchAutomationRequestStatus value)
        {
            return value switch
            {
                PatchAutomationRequestStatus.Disabled => "disabled",
                PatchAutomationRequestStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchAutomationRequestStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => PatchAutomationRequestStatus.Disabled,
                "enabled" => PatchAutomationRequestStatus.Enabled,
                _ => null,
            };
        }
    }
}