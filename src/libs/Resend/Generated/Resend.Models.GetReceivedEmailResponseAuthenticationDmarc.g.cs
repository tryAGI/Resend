
#nullable enable

namespace Resend
{
    /// <summary>
    /// The DMARC verdict.
    /// </summary>
    public enum GetReceivedEmailResponseAuthenticationDmarc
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
    public static class GetReceivedEmailResponseAuthenticationDmarcExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetReceivedEmailResponseAuthenticationDmarc value)
        {
            return value switch
            {
                GetReceivedEmailResponseAuthenticationDmarc.Disabled => "disabled",
                GetReceivedEmailResponseAuthenticationDmarc.Fail => "fail",
                GetReceivedEmailResponseAuthenticationDmarc.Gray => "gray",
                GetReceivedEmailResponseAuthenticationDmarc.Pass => "pass",
                GetReceivedEmailResponseAuthenticationDmarc.ProcessingFailed => "processing_failed",
                GetReceivedEmailResponseAuthenticationDmarc.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetReceivedEmailResponseAuthenticationDmarc? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => GetReceivedEmailResponseAuthenticationDmarc.Disabled,
                "fail" => GetReceivedEmailResponseAuthenticationDmarc.Fail,
                "gray" => GetReceivedEmailResponseAuthenticationDmarc.Gray,
                "pass" => GetReceivedEmailResponseAuthenticationDmarc.Pass,
                "processing_failed" => GetReceivedEmailResponseAuthenticationDmarc.ProcessingFailed,
                "unknown" => GetReceivedEmailResponseAuthenticationDmarc.Unknown,
                _ => null,
            };
        }
    }
}