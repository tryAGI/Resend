
#nullable enable

namespace Resend
{
    /// <summary>
    ///
    /// </summary>
    public enum SecurityCheckSdkVersionFindingObject
    {
        /// <summary>
        ///
        /// </summary>
        SdkVersion,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SecurityCheckSdkVersionFindingObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SecurityCheckSdkVersionFindingObject value)
        {
            return value switch
            {
                SecurityCheckSdkVersionFindingObject.SdkVersion => "sdk_version",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SecurityCheckSdkVersionFindingObject? ToEnum(string value)
        {
            return value switch
            {
                "sdk_version" => SecurityCheckSdkVersionFindingObject.SdkVersion,
                _ => null,
            };
        }
    }
}