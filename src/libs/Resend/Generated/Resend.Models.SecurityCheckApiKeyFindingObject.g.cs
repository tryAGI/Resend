
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public enum SecurityCheckApiKeyFindingObject
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SecurityCheckApiKeyFindingObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SecurityCheckApiKeyFindingObject value)
        {
            return value switch
            {
                SecurityCheckApiKeyFindingObject.ApiKey => "api_key",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SecurityCheckApiKeyFindingObject? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => SecurityCheckApiKeyFindingObject.ApiKey,
                _ => null,
            };
        }
    }
}