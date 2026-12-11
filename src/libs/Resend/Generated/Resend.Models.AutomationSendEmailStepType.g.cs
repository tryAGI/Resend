
#nullable enable

namespace Resend
{
    /// <summary>
    /// The type of automation step.
    /// </summary>
    public enum AutomationSendEmailStepType
    {
        /// <summary>
        ///
        /// </summary>
        SendEmail,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutomationSendEmailStepTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationSendEmailStepType value)
        {
            return value switch
            {
                AutomationSendEmailStepType.SendEmail => "send_email",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationSendEmailStepType? ToEnum(string value)
        {
            return value switch
            {
                "send_email" => AutomationSendEmailStepType.SendEmail,
                _ => null,
            };
        }
    }
}