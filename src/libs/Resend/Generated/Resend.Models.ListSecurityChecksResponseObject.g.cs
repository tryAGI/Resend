
#nullable enable

namespace Resend
{
    /// <summary>
    /// Type of the response object.
    /// </summary>
    public enum ListSecurityChecksResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        List,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSecurityChecksResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSecurityChecksResponseObject value)
        {
            return value switch
            {
                ListSecurityChecksResponseObject.List => "list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSecurityChecksResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "list" => ListSecurityChecksResponseObject.List,
                _ => null,
            };
        }
    }
}