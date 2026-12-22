
#nullable enable

namespace Resend
{
    /// <summary>
    /// The type of object.
    /// </summary>
    public enum SecurityCheckObject
    {
        /// <summary>
        ///
        /// </summary>
        SecurityCheck,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SecurityCheckObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SecurityCheckObject value)
        {
            return value switch
            {
                SecurityCheckObject.SecurityCheck => "security_check",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SecurityCheckObject? ToEnum(string value)
        {
            return value switch
            {
                "security_check" => SecurityCheckObject.SecurityCheck,
                _ => null,
            };
        }
    }
}