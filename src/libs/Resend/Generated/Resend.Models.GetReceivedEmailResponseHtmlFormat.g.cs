
#nullable enable

namespace Resend
{
    /// <summary>
    /// How inline images appear in `html`, as base64 `data:` URIs or as `cid:` references.<br/>
    /// Example: data_uri
    /// </summary>
    public enum GetReceivedEmailResponseHtmlFormat
    {
        /// <summary>
        /// ` URIs or as `cid:` references.
        /// </summary>
        Cid,
        /// <summary>
        ///
        /// </summary>
        DataUri,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetReceivedEmailResponseHtmlFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetReceivedEmailResponseHtmlFormat value)
        {
            return value switch
            {
                GetReceivedEmailResponseHtmlFormat.Cid => "cid",
                GetReceivedEmailResponseHtmlFormat.DataUri => "data_uri",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetReceivedEmailResponseHtmlFormat? ToEnum(string value)
        {
            return value switch
            {
                "cid" => GetReceivedEmailResponseHtmlFormat.Cid,
                "data_uri" => GetReceivedEmailResponseHtmlFormat.DataUri,
                _ => null,
            };
        }
    }
}