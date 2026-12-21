
#nullable enable

namespace Resend
{
    /// <summary>
    /// The error name.
    /// </summary>
    public enum ResourceLockedErrorName
    {
        /// <summary>
        ///
        /// </summary>
        ResourceLocked,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResourceLockedErrorNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResourceLockedErrorName value)
        {
            return value switch
            {
                ResourceLockedErrorName.ResourceLocked => "resource_locked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResourceLockedErrorName? ToEnum(string value)
        {
            return value switch
            {
                "resource_locked" => ResourceLockedErrorName.ResourceLocked,
                _ => null,
            };
        }
    }
}