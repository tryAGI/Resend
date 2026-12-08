
#nullable enable

namespace Resend
{
    /// <summary>
    /// The current status of the resource that uses this one.
    /// </summary>
    public enum ResourceInUseErrorUsedByItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Draining,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResourceInUseErrorUsedByItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResourceInUseErrorUsedByItemStatus value)
        {
            return value switch
            {
                ResourceInUseErrorUsedByItemStatus.Draining => "draining",
                ResourceInUseErrorUsedByItemStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResourceInUseErrorUsedByItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "draining" => ResourceInUseErrorUsedByItemStatus.Draining,
                "enabled" => ResourceInUseErrorUsedByItemStatus.Enabled,
                _ => null,
            };
        }
    }
}