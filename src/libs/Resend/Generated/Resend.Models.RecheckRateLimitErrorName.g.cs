
#nullable enable

namespace Resend
{
    /// <summary>
    /// The error name.
    /// </summary>
    public enum RecheckRateLimitErrorName
    {
        /// <summary>
        ///
        /// </summary>
        RateLimitExceeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RecheckRateLimitErrorNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RecheckRateLimitErrorName value)
        {
            return value switch
            {
                RecheckRateLimitErrorName.RateLimitExceeded => "rate_limit_exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RecheckRateLimitErrorName? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit_exceeded" => RecheckRateLimitErrorName.RateLimitExceeded,
                _ => null,
            };
        }
    }
}