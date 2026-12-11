
#nullable enable

namespace Resend
{
    /// <summary>
    /// The type of automation step.
    /// </summary>
    public enum AutomationContactUpdateStepType
    {
        /// <summary>
        ///
        /// </summary>
        ContactUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutomationContactUpdateStepTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationContactUpdateStepType value)
        {
            return value switch
            {
                AutomationContactUpdateStepType.ContactUpdate => "contact_update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationContactUpdateStepType? ToEnum(string value)
        {
            return value switch
            {
                "contact_update" => AutomationContactUpdateStepType.ContactUpdate,
                _ => null,
            };
        }
    }
}