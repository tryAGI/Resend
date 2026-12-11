
#nullable enable

namespace Resend
{
    /// <summary>
    /// The status of the email.<br/>
    /// Example: delivered
    /// </summary>
    public enum ListEmailsItemLastEvent
    {
        /// <summary>
        ///
        /// </summary>
        Bounced,
        /// <summary>
        ///
        /// </summary>
        Canceled,
        /// <summary>
        ///
        /// </summary>
        Clicked,
        /// <summary>
        ///
        /// </summary>
        Complained,
        /// <summary>
        ///
        /// </summary>
        Delivered,
        /// <summary>
        ///
        /// </summary>
        DeliveryDelayed,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
        /// <summary>
        ///
        /// </summary>
        Opened,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Scheduled,
        /// <summary>
        ///
        /// </summary>
        Sent,
        /// <summary>
        ///
        /// </summary>
        Suppressed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListEmailsItemLastEventExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListEmailsItemLastEvent value)
        {
            return value switch
            {
                ListEmailsItemLastEvent.Bounced => "bounced",
                ListEmailsItemLastEvent.Canceled => "canceled",
                ListEmailsItemLastEvent.Clicked => "clicked",
                ListEmailsItemLastEvent.Complained => "complained",
                ListEmailsItemLastEvent.Delivered => "delivered",
                ListEmailsItemLastEvent.DeliveryDelayed => "delivery_delayed",
                ListEmailsItemLastEvent.Failed => "failed",
                ListEmailsItemLastEvent.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                ListEmailsItemLastEvent.Opened => "opened",
                ListEmailsItemLastEvent.Queued => "queued",
                ListEmailsItemLastEvent.Scheduled => "scheduled",
                ListEmailsItemLastEvent.Sent => "sent",
                ListEmailsItemLastEvent.Suppressed => "suppressed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListEmailsItemLastEvent? ToEnum(string value)
        {
            return value switch
            {
                "bounced" => ListEmailsItemLastEvent.Bounced,
                "canceled" => ListEmailsItemLastEvent.Canceled,
                "clicked" => ListEmailsItemLastEvent.Clicked,
                "complained" => ListEmailsItemLastEvent.Complained,
                "delivered" => ListEmailsItemLastEvent.Delivered,
                "delivery_delayed" => ListEmailsItemLastEvent.DeliveryDelayed,
                "failed" => ListEmailsItemLastEvent.Failed,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => ListEmailsItemLastEvent.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                "opened" => ListEmailsItemLastEvent.Opened,
                "queued" => ListEmailsItemLastEvent.Queued,
                "scheduled" => ListEmailsItemLastEvent.Scheduled,
                "sent" => ListEmailsItemLastEvent.Sent,
                "suppressed" => ListEmailsItemLastEvent.Suppressed,
                _ => null,
            };
        }
    }
}