
#nullable enable

namespace Resend
{
    /// <summary>
    /// The SPF verdict.
    /// </summary>
    public enum GetReceivedEmailResponseAuthenticationSpf
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Fail,
        /// <summary>
        ///
        /// </summary>
        Gray,
        /// <summary>
        ///
        /// </summary>
        Pass,
        /// <summary>
        ///
        /// </summary>
        ProcessingFailed,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetReceivedEmailResponseAuthenticationSpfExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetReceivedEmailResponseAuthenticationSpf value)
        {
            return value switch
            {
                GetReceivedEmailResponseAuthenticationSpf.Disabled => "disabled",
                GetReceivedEmailResponseAuthenticationSpf.Fail => "fail",
                GetReceivedEmailResponseAuthenticationSpf.Gray => "gray",
                GetReceivedEmailResponseAuthenticationSpf.Pass => "pass",
                GetReceivedEmailResponseAuthenticationSpf.ProcessingFailed => "processing_failed",
                GetReceivedEmailResponseAuthenticationSpf.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetReceivedEmailResponseAuthenticationSpf? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => GetReceivedEmailResponseAuthenticationSpf.Disabled,
                "fail" => GetReceivedEmailResponseAuthenticationSpf.Fail,
                "gray" => GetReceivedEmailResponseAuthenticationSpf.Gray,
                "pass" => GetReceivedEmailResponseAuthenticationSpf.Pass,
                "processing_failed" => GetReceivedEmailResponseAuthenticationSpf.ProcessingFailed,
                "unknown" => GetReceivedEmailResponseAuthenticationSpf.Unknown,
                _ => null,
            };
        }
    }
}