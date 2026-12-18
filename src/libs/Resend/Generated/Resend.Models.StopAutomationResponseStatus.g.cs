
#nullable enable

namespace Resend
{
    /// <summary>
    /// The status of the automation after stopping.<br/>
    /// - `disabled`: the automation is off and no runs are in progress.<br/>
    /// - `draining`: `drain` was `true` and runs are still in progress. No new runs start, and the automation becomes `disabled` when its last run ends.<br/>
    /// Example: disabled
    /// </summary>
    public enum StopAutomationResponseStatus
    {
        /// <summary>
        /// the automation is off and no runs are in progress.
        /// </summary>
        Disabled,
        /// <summary>
        /// `drain` was `true` and runs are still in progress. No new runs start, and the automation becomes `disabled` when its last run ends.
        /// </summary>
        Draining,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StopAutomationResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StopAutomationResponseStatus value)
        {
            return value switch
            {
                StopAutomationResponseStatus.Disabled => "disabled",
                StopAutomationResponseStatus.Draining => "draining",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StopAutomationResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => StopAutomationResponseStatus.Disabled,
                "draining" => StopAutomationResponseStatus.Draining,
                _ => null,
            };
        }
    }
}