
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public enum AutomationsListStatus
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
    public static class AutomationsListStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationsListStatus value)
        {
            return value switch
            {
                AutomationsListStatus.Disabled => "disabled",
                AutomationsListStatus.Draining => "draining",
                AutomationsListStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationsListStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutomationsListStatus.Disabled,
                "draining" => AutomationsListStatus.Draining,
                "enabled" => AutomationsListStatus.Enabled,
                _ => null,
            };
        }
    }
}