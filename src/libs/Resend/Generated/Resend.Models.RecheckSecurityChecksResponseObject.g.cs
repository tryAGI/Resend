
#nullable enable

namespace Resend
{
    /// <summary>
    /// The type of object.
    /// </summary>
    public enum RecheckSecurityChecksResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        SecurityCheckRecheck,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RecheckSecurityChecksResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RecheckSecurityChecksResponseObject value)
        {
            return value switch
            {
                RecheckSecurityChecksResponseObject.SecurityCheckRecheck => "security_check_recheck",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RecheckSecurityChecksResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "security_check_recheck" => RecheckSecurityChecksResponseObject.SecurityCheckRecheck,
                _ => null,
            };
        }
    }
}