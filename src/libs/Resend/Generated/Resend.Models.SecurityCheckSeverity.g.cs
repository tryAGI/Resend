
#nullable enable

namespace Resend
{
    /// <summary>
    /// How much the check counts toward the security score.
    /// </summary>
    public enum SecurityCheckSeverity
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SecurityCheckSeverityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SecurityCheckSeverity value)
        {
            return value switch
            {
                SecurityCheckSeverity.High => "high",
                SecurityCheckSeverity.Low => "low",
                SecurityCheckSeverity.Medium => "medium",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SecurityCheckSeverity? ToEnum(string value)
        {
            return value switch
            {
                "high" => SecurityCheckSeverity.High,
                "low" => SecurityCheckSeverity.Low,
                "medium" => SecurityCheckSeverity.Medium,
                _ => null,
            };
        }
    }
}