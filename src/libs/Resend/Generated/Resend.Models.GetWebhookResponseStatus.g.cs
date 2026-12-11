
#nullable enable

namespace Resend
{
    /// <summary>
    /// The status of the webhook.<br/>
    /// Example: enabled
    /// </summary>
    public enum GetWebhookResponseStatus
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
    public static class GetWebhookResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetWebhookResponseStatus value)
        {
            return value switch
            {
                GetWebhookResponseStatus.Disabled => "disabled",
                GetWebhookResponseStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetWebhookResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => GetWebhookResponseStatus.Disabled,
                "enabled" => GetWebhookResponseStatus.Enabled,
                _ => null,
            };
        }
    }
}