
#nullable enable

namespace Resend
{
    /// <summary>
    /// Default Value: data_uri
    /// </summary>
    public enum EmailsGetReceivingHtmlFormat
    {
        /// <summary>
        /// ` URIs. `cid` keeps the `cid:` references, which match the `content_id` of the attachments. Check `html_format` in the response for the form the API returned.
        /// </summary>
        Cid,
        /// <summary>
        /// ` URIs. `cid` keeps the `cid:` references, which match the `content_id` of the attachments. Check `html_format` in the response for the form the API returned.
        /// </summary>
        DataUri,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailsGetReceivingHtmlFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailsGetReceivingHtmlFormat value)
        {
            return value switch
            {
                EmailsGetReceivingHtmlFormat.Cid => "cid",
                EmailsGetReceivingHtmlFormat.DataUri => "data_uri",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailsGetReceivingHtmlFormat? ToEnum(string value)
        {
            return value switch
            {
                "cid" => EmailsGetReceivingHtmlFormat.Cid,
                "data_uri" => EmailsGetReceivingHtmlFormat.DataUri,
                _ => null,
            };
        }
    }
}