
#nullable enable

namespace Resend
{
    /// <summary>
    /// The type of automation step.
    /// </summary>
    public enum AutomationGenericStepType
    {
        /// <summary>
        ///
        /// </summary>
        AddToSegment,
        /// <summary>
        ///
        /// </summary>
        Condition,
        /// <summary>
        ///
        /// </summary>
        ContactDelete,
        /// <summary>
        ///
        /// </summary>
        Delay,
        /// <summary>
        ///
        /// </summary>
        SkipRepeats,
        /// <summary>
        ///
        /// </summary>
        TopicUpdate,
        /// <summary>
        ///
        /// </summary>
        Trigger,
        /// <summary>
        ///
        /// </summary>
        WaitForEvent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutomationGenericStepTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationGenericStepType value)
        {
            return value switch
            {
                AutomationGenericStepType.AddToSegment => "add_to_segment",
                AutomationGenericStepType.Condition => "condition",
                AutomationGenericStepType.ContactDelete => "contact_delete",
                AutomationGenericStepType.Delay => "delay",
                AutomationGenericStepType.SkipRepeats => "skip_repeats",
                AutomationGenericStepType.TopicUpdate => "topic_update",
                AutomationGenericStepType.Trigger => "trigger",
                AutomationGenericStepType.WaitForEvent => "wait_for_event",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationGenericStepType? ToEnum(string value)
        {
            return value switch
            {
                "add_to_segment" => AutomationGenericStepType.AddToSegment,
                "condition" => AutomationGenericStepType.Condition,
                "contact_delete" => AutomationGenericStepType.ContactDelete,
                "delay" => AutomationGenericStepType.Delay,
                "skip_repeats" => AutomationGenericStepType.SkipRepeats,
                "topic_update" => AutomationGenericStepType.TopicUpdate,
                "trigger" => AutomationGenericStepType.Trigger,
                "wait_for_event" => AutomationGenericStepType.WaitForEvent,
                _ => null,
            };
        }
    }
}