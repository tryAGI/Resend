
#nullable enable

namespace Resend
{
    /// <summary>
    /// The DKIM verdict.
    /// </summary>
    public enum GetReceivedEmailResponseAuthenticationDkim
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
    public static class GetReceivedEmailResponseAuthenticationDkimExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetReceivedEmailResponseAuthenticationDkim value)
        {
            return value switch
            {
                GetReceivedEmailResponseAuthenticationDkim.Disabled => "disabled",
                GetReceivedEmailResponseAuthenticationDkim.Fail => "fail",
                GetReceivedEmailResponseAuthenticationDkim.Gray => "gray",
                GetReceivedEmailResponseAuthenticationDkim.Pass => "pass",
                GetReceivedEmailResponseAuthenticationDkim.ProcessingFailed => "processing_failed",
                GetReceivedEmailResponseAuthenticationDkim.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetReceivedEmailResponseAuthenticationDkim? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => GetReceivedEmailResponseAuthenticationDkim.Disabled,
                "fail" => GetReceivedEmailResponseAuthenticationDkim.Fail,
                "gray" => GetReceivedEmailResponseAuthenticationDkim.Gray,
                "pass" => GetReceivedEmailResponseAuthenticationDkim.Pass,
                "processing_failed" => GetReceivedEmailResponseAuthenticationDkim.ProcessingFailed,
                "unknown" => GetReceivedEmailResponseAuthenticationDkim.Unknown,
                _ => null,
            };
        }
    }
}