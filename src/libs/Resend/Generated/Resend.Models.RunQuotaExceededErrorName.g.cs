
#nullable enable

namespace Resend
{
    /// <summary>
    /// The error name.
    /// </summary>
    public enum RunQuotaExceededErrorName
    {
        /// <summary>
        ///
        /// </summary>
        RunQuotaExceeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RunQuotaExceededErrorNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RunQuotaExceededErrorName value)
        {
            return value switch
            {
                RunQuotaExceededErrorName.RunQuotaExceeded => "run_quota_exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RunQuotaExceededErrorName? ToEnum(string value)
        {
            return value switch
            {
                "run_quota_exceeded" => RunQuotaExceededErrorName.RunQuotaExceeded,
                _ => null,
            };
        }
    }
}