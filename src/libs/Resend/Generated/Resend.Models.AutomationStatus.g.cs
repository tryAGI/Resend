
#nullable enable

namespace Resend
{
    /// <summary>
    /// The current status of the automation.<br/>
    /// - `enabled`: the automation is on, and new runs start when its trigger event is received.<br/>
    /// - `disabled`: the automation is off, and no runs start or are in progress.<br/>
    /// - `draining`: the automation was stopped while runs were in progress. No new runs start, the running ones finish, and it becomes `disabled` when its last run ends.
    /// </summary>
    public enum AutomationStatus
    {
        /// <summary>
        /// the automation is off, and no runs start or are in progress.
        /// </summary>
        Disabled,
        /// <summary>
        /// the automation was stopped while runs were in progress. No new runs start, the running ones finish, and it becomes `disabled` when its last run ends.
        /// </summary>
        Draining,
        /// <summary>
        /// the automation is on, and new runs start when its trigger event is received.
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutomationStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationStatus value)
        {
            return value switch
            {
                AutomationStatus.Disabled => "disabled",
                AutomationStatus.Draining => "draining",
                AutomationStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutomationStatus.Disabled,
                "draining" => AutomationStatus.Draining,
                "enabled" => AutomationStatus.Enabled,
                _ => null,
            };
        }
    }
}