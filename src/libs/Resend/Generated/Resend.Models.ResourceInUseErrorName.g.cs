
#nullable enable

namespace Resend
{
    /// <summary>
    /// The error name.
    /// </summary>
    public enum ResourceInUseErrorName
    {
        /// <summary>
        ///
        /// </summary>
        ResourceInUse,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResourceInUseErrorNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResourceInUseErrorName value)
        {
            return value switch
            {
                ResourceInUseErrorName.ResourceInUse => "resource_in_use",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResourceInUseErrorName? ToEnum(string value)
        {
            return value switch
            {
                "resource_in_use" => ResourceInUseErrorName.ResourceInUse,
                _ => null,
            };
        }
    }
}