
#nullable enable

namespace Resend
{
    /// <summary>
    /// The current status of the automation.<br/>
    /// - `enabled`: the automation is on, and new runs start when its trigger event is received.<br/>
    /// - `disabled`: the automation is off, and no runs start or are in progress.<br/>
    /// - `draining`: the automation was stopped while runs were in progress. No new runs start, the running ones finish, and it becomes `disabled` when its last run ends.
    /// </summary>
    public enum AutomationListItemStatus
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
    public static class AutomationListItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationListItemStatus value)
        {
            return value switch
            {
                AutomationListItemStatus.Disabled => "disabled",
                AutomationListItemStatus.Draining => "draining",
                AutomationListItemStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationListItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutomationListItemStatus.Disabled,
                "draining" => AutomationListItemStatus.Draining,
                "enabled" => AutomationListItemStatus.Enabled,
                _ => null,
            };
        }
    }
}