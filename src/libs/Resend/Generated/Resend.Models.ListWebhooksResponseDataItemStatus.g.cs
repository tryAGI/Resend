
#nullable enable

namespace Resend
{
    /// <summary>
    /// The status of the webhook.<br/>
    /// Example: enabled
    /// </summary>
    public enum ListWebhooksResponseDataItemStatus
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
    public static class ListWebhooksResponseDataItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListWebhooksResponseDataItemStatus value)
        {
            return value switch
            {
                ListWebhooksResponseDataItemStatus.Disabled => "disabled",
                ListWebhooksResponseDataItemStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListWebhooksResponseDataItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => ListWebhooksResponseDataItemStatus.Disabled,
                "enabled" => ListWebhooksResponseDataItemStatus.Enabled,
                _ => null,
            };
        }
    }
}