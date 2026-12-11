
#nullable enable

namespace Resend
{
    /// <summary>
    /// The status of the email.<br/>
    /// Example: delivered
    /// </summary>
    public enum EmailLastEvent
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
    public static class EmailLastEventExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailLastEvent value)
        {
            return value switch
            {
                EmailLastEvent.Bounced => "bounced",
                EmailLastEvent.Canceled => "canceled",
                EmailLastEvent.Clicked => "clicked",
                EmailLastEvent.Complained => "complained",
                EmailLastEvent.Delivered => "delivered",
                EmailLastEvent.DeliveryDelayed => "delivery_delayed",
                EmailLastEvent.Failed => "failed",
                EmailLastEvent.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                EmailLastEvent.Opened => "opened",
                EmailLastEvent.Queued => "queued",
                EmailLastEvent.Scheduled => "scheduled",
                EmailLastEvent.Sent => "sent",
                EmailLastEvent.Suppressed => "suppressed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailLastEvent? ToEnum(string value)
        {
            return value switch
            {
                "bounced" => EmailLastEvent.Bounced,
                "canceled" => EmailLastEvent.Canceled,
                "clicked" => EmailLastEvent.Clicked,
                "complained" => EmailLastEvent.Complained,
                "delivered" => EmailLastEvent.Delivered,
                "delivery_delayed" => EmailLastEvent.DeliveryDelayed,
                "failed" => EmailLastEvent.Failed,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => EmailLastEvent.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                "opened" => EmailLastEvent.Opened,
                "queued" => EmailLastEvent.Queued,
                "scheduled" => EmailLastEvent.Scheduled,
                "sent" => EmailLastEvent.Sent,
                "suppressed" => EmailLastEvent.Suppressed,
                _ => null,
            };
        }
    }
}