
#nullable enable

namespace Resend
{
    /// <summary>
    /// `unknown` means the check hasn't run yet, or couldn't reach a result.
    /// </summary>
    public enum SecurityCheckStatus
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Passed,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SecurityCheckStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SecurityCheckStatus value)
        {
            return value switch
            {
                SecurityCheckStatus.Failed => "failed",
                SecurityCheckStatus.Passed => "passed",
                SecurityCheckStatus.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SecurityCheckStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => SecurityCheckStatus.Failed,
                "passed" => SecurityCheckStatus.Passed,
                "unknown" => SecurityCheckStatus.Unknown,
                _ => null,
            };
        }
    }
}